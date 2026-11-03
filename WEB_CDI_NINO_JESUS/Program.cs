using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Authorization;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;
using System.Security.Claims;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Todas las acciones MVC requieren una sesión, salvo las marcadas AllowAnonymous.
var authenticatedUsersPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter(authenticatedUsersPolicy));
});

builder.Services.AddAuthorization(options =>
{
    foreach (var permission in WebPermissions.All)
    {
        options.AddPolicy(permission, policy =>
        {
            policy
                .RequireAuthenticatedUser()
                .RequireClaim(WebPermissions.ClaimType, permission);
        });
    }

    options.AddPolicy(WebPermissions.PersonalAccess, policy =>
    {
        policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context =>
                context.User.HasAnyPermission(WebPermissions.PersonalSections));
    });
});

// Mantener claves propias de esta aplicación para cookies y antiforgery.
// El almacén dedicado evita claves antiguas de otros procesos o perfiles.
var dataProtection = builder.Services
    .AddDataProtection()
    .SetApplicationName("WEB_CDI_NINO_JESUS");

if (OperatingSystem.IsWindows())
{
    var keyDirectory = builder.Configuration["DataProtection:KeyDirectory"];
    if (string.IsNullOrWhiteSpace(keyDirectory))
    {
        keyDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CDI-Nino-Jesus",
            "WEB_CDI_NINO_JESUS",
            "DataProtection-Keys");
    }

    dataProtection
        .PersistKeysToFileSystem(new DirectoryInfo(keyDirectory))
        .ProtectKeysWithDpapi();
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ApiBearerTokenHandler>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".CDI.NinoJesus.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var lastCheck = context.Properties.GetString("security_permissions_checked_at");
                if (DateTimeOffset.TryParse(lastCheck, out var checkedAt) &&
                    DateTimeOffset.UtcNow - checkedAt < TimeSpan.FromSeconds(45)) return;

                try
                {
                    // La petición ocurre dentro de OnValidatePrincipal. Pasar el
                    // token explícitamente evita que ApiBearerTokenHandler llame
                    // a GetTokenAsync y vuelva a autenticar esta misma cookie.
                    var accessToken = context.Properties.GetTokenValue("access_token");
                    if (string.IsNullOrWhiteSpace(accessToken))
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        return;
                    }

                    var clients = context.HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>();
                    using var request = new HttpRequestMessage(HttpMethod.Get, "api/Auth/permisos-actuales");
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                    using var response = await clients.CreateClient("API").SendAsync(request);
                    if (!response.IsSuccessStatusCode)
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        return;
                    }

                    using var payload = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                    if (!payload.RootElement.TryGetProperty("permisos", out var permissionsElement) ||
                        permissionsElement.ValueKind != JsonValueKind.Array)
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        return;
                    }

                    var identity = context.Principal?.Identity as ClaimsIdentity;
                    if (identity is null) { context.RejectPrincipal(); return; }
                    foreach (var claim in identity.FindAll(WebPermissions.ClaimType).ToList()) identity.RemoveClaim(claim);
                    foreach (var permission in permissionsElement.EnumerateArray())
                        if (permission.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(permission.GetString()))
                            identity.AddClaim(new Claim(WebPermissions.ClaimType, permission.GetString()!));

                    if (payload.RootElement.TryGetProperty("rol", out var roleElement) && roleElement.ValueKind == JsonValueKind.String)
                    {
                        foreach (var claim in identity.FindAll(ClaimTypes.Role).ToList()) identity.RemoveClaim(claim);
                        if (!string.IsNullOrWhiteSpace(roleElement.GetString())) identity.AddClaim(new Claim(ClaimTypes.Role, roleElement.GetString()!));
                    }
                    context.Properties.SetString("security_permissions_checked_at", DateTimeOffset.UtcNow.ToString("O"));
                    context.ShouldRenew = true;
                }
                catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
                {
                    var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("CookiePermissionRefresh");
                    logger.LogError(exception, "No fue posible actualizar los permisos actuales de la sesión MVC.");
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

// HttpClient para comunicarse con la API
builder.Services.AddHttpClient("API", client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? "https://cdi-nino-jesus.onrender.com";
    client.BaseAddress = new Uri(baseUrl.EndsWith('/') ? baseUrl : $"{baseUrl}/");
}).AddHttpMessageHandler<ApiBearerTokenHandler>();

var app = builder.Build();

// Configuración del entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.CacheControl = "no-store, no-cache, max-age=0";
            context.Response.Headers.Pragma = "no-cache";
            context.Response.Headers.Expires = "0";
            return Task.CompletedTask;
        });
    }

    await next();
});

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
