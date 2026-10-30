using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class LoginController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<LoginController> _logger;

    public LoginController(
        IHttpClientFactory httpClientFactory,
        ILogger<LoginController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index(string? returnUrl = null)
    {
        Response.Headers.CacheControl = "no-store, no-cache, max-age=0";
        Response.Headers.Pragma = "no-cache";
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var client = _httpClientFactory.CreateClient("API");
            using var response = await client.PostAsJsonAsync(
                "api/Auth/login",
                new { model.Usuario, model.Contrasena });
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "La API rechazó el inicio de sesión. HTTP {StatusCode}.",
                    (int)response.StatusCode);

                var message = response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    ? ReadApiMessage(responseBody) ?? "Usuario o contraseña incorrectos."
                    : $"No fue posible iniciar sesión porque el servicio respondió HTTP {(int)response.StatusCode}.";

                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            using var responseJson = JsonDocument.Parse(responseBody);
            if (!responseJson.RootElement.TryGetProperty("token", out var tokenElement) ||
                tokenElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(tokenElement.GetString()))
            {
                _logger.LogError("La API respondió éxito al login sin incluir un JWT.");
                ModelState.AddModelError(string.Empty, "La respuesta del servicio de autenticación no es válida.");
                return View(model);
            }

            var token = tokenElement.GetString()!;
            var (claims, expiresAt) = ReadIdentityFromJwt(token);
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = false,
                ExpiresUtc = expiresAt
            };
            properties.StoreTokens(new[]
            {
                new AuthenticationToken { Name = "access_token", Value = token },
                new AuthenticationToken { Name = "token_type", Value = "Bearer" },
                new AuthenticationToken { Name = "expires_at", Value = expiresAt.ToString("O") }
            });

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);

            return RedirectToLocal(model.ReturnUrl);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "No se pudo comunicar con la API de autenticación.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio de inicio de sesión. Inténtelo nuevamente.");
            return View(model);
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException)
        {
            _logger.LogError(ex, "La respuesta de login no pudo convertirse en una sesión válida.");
            ModelState.AddModelError(string.Empty, "El servicio devolvió una respuesta de inicio de sesión no válida.");
            return View(model);
        }
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccesoDenegado()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }

    private static (List<Claim> Claims, DateTimeOffset ExpiresAt) ReadIdentityFromJwt(string token)
    {
        var sections = token.Split('.');
        if (sections.Length != 3)
            throw new FormatException("El JWT no tiene el formato esperado.");

        var payload = sections[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var json = JsonDocument.Parse(Convert.FromBase64String(payload));
        var root = json.RootElement;

        var id = ReadClaimValues(root, "nameid", ClaimTypes.NameIdentifier).FirstOrDefault();
        var username = ReadClaimValues(root, "unique_name", ClaimTypes.Name, "name").FirstOrDefault();
        var roles = ReadClaimValues(root, "role", ClaimTypes.Role, "roles").ToList();
        var permissions = ReadClaimValues(root, "permiso").Distinct(StringComparer.Ordinal).ToList();

        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(username) || roles.Count == 0)
            throw new InvalidOperationException("El JWT no contiene los claims de identidad esperados.");

        if (!root.TryGetProperty("exp", out var expElement) || !expElement.TryGetInt64(out var exp))
            throw new InvalidOperationException("El JWT no contiene una fecha de expiración válida.");

        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(exp);
        if (expiresAt <= DateTimeOffset.UtcNow)
            throw new InvalidOperationException("El JWT recibido ya expiró.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id),
            new(ClaimTypes.Name, username)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim("permiso", permission)));

        return (claims, expiresAt);
    }

    private static IEnumerable<string> ReadClaimValues(JsonElement payload, params string[] claimNames)
    {
        foreach (var claimName in claimNames)
        {
            if (!payload.TryGetProperty(claimName, out var value))
                continue;

            if (value.ValueKind == JsonValueKind.String)
            {
                var claim = value.GetString();
                if (!string.IsNullOrWhiteSpace(claim)) yield return claim;
            }
            else if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in value.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item.GetString()))
                        yield return item.GetString()!;
            }
        }
    }

    private static string? ReadApiMessage(string responseBody)
    {
        try
        {
            using var json = JsonDocument.Parse(responseBody);
            return json.RootElement.TryGetProperty("mensaje", out var message) &&
                   message.ValueKind == JsonValueKind.String
                ? message.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
