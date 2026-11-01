using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;

namespace WEB_CDI_NINO_JESUS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(
        ILogger<HomeController> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    [AllowAnonymous]
    public IActionResult Index(string? area = null)
    {
        ViewBag.Area = area is "infantil" or "personal" or "inventario" or "administracion" ? area : string.Empty;
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> SolicitarEmpleo()
    {
        var model = new PostulacionPublicaViewModel();
        await CargarCargosAsync(model);
        return View(model);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SolicitarEmpleo(
        PostulacionPublicaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarCargosAsync(model);
            return View(model);
        }

        try
        {
            var client = _httpClientFactory.CreateClient("API");
            var payload = new
            {
                model.NombresApellidos,
                model.LugarNacimiento,
                model.FechaNacimiento,
                model.Direccion,
                model.Cedula,
                model.Telefono,
                model.Correo,
                model.EstadoCivil,
                model.ProfesionOficio,
                model.NombreConyuge,
                model.OcupacionConyuge,
                model.LugarTrabajoConyuge,
                model.IdCargo
            };

            using var response = await client.PostAsJsonAsync(
                "api/SolicitudesEmpleo/postulacion-publica",
                payload);

            if (response.IsSuccessStatusCode)
            {
                TempData["SolicitudPublicaEnviada"] = "true";
                return RedirectToAction(nameof(SolicitudEnviada));
            }

            var message = response.StatusCode == HttpStatusCode.BadRequest
                ? await LeerMensajeErrorAsync(response)
                    ?? "Revise la información del formulario y el cargo seleccionado."
                : "No fue posible enviar la solicitud en este momento. Inténtelo más tarde.";

            _logger.LogWarning(
                "La API rechazó una postulación pública. HTTP {StatusCode}.",
                (int)response.StatusCode);
            ModelState.AddModelError(string.Empty, message);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "No se pudo enviar una postulación pública a la API.");
            ModelState.AddModelError(
                string.Empty,
                "No se pudo conectar con el servicio. Inténtelo nuevamente más tarde.");
        }
        catch (TaskCanceledException exception)
        {
            _logger.LogError(exception, "La API tardó demasiado en recibir una postulación pública.");
            ModelState.AddModelError(
                string.Empty,
                "El servicio está tardando en responder. Inténtelo nuevamente más tarde.");
        }

        await CargarCargosAsync(model);
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult SolicitudEnviada()
    {
        if (!string.Equals(
                TempData["SolicitudPublicaEnviada"] as string,
                "true",
                StringComparison.Ordinal))
        {
            return RedirectToAction(nameof(Index));
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task CargarCargosAsync(PostulacionPublicaViewModel model)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            using var response = await client.GetAsync(
                "api/SolicitudesEmpleo/cargos-publicos");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "La API no pudo cargar el catálogo público de cargos. HTTP {StatusCode}.",
                    (int)response.StatusCode);
                model.Cargos = [];
                ViewBag.CargosDisponibles = false;
                return;
            }

            model.Cargos = await response.Content.ReadFromJsonAsync<List<CargoViewModel>>() ?? [];
            ViewBag.CargosDisponibles = model.Cargos.Count > 0;
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el catálogo público de cargos.");
            model.Cargos = [];
            ViewBag.CargosDisponibles = false;
        }
    }

    private static async Task<string?> LeerMensajeErrorAsync(HttpResponseMessage response)
    {
        try
        {
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = document.RootElement;

            if (root.TryGetProperty("mensaje", out var message) &&
                message.ValueKind == JsonValueKind.String)
            {
                return message.GetString();
            }

            if (root.TryGetProperty("errors", out var errors) &&
                errors.ValueKind == JsonValueKind.Object)
            {
                var validationMessages = errors.EnumerateObject()
                    .SelectMany(error => error.Value.ValueKind == JsonValueKind.Array
                        ? error.Value.EnumerateArray()
                            .Where(value => value.ValueKind == JsonValueKind.String)
                            .Select(value => value.GetString())
                        : [])
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Distinct(StringComparer.Ordinal)
                    .ToList();

                if (validationMessages.Count > 0)
                {
                    return string.Join(" ", validationMessages);
                }
            }
        }
        catch (JsonException)
        {
            // Use el mensaje general de validación del formulario.
        }

        return null;
    }
}
