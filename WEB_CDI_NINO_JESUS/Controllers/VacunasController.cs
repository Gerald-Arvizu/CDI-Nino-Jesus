using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class VacunasController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<VacunasController> _logger;

    public VacunasController(IHttpClientFactory httpClientFactory, ILogger<VacunasController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    public async Task<IActionResult> Index(string? busqueda)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Vacunas");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el catálogo de vacunas.");
                return View(new List<VacunaViewModel>());
            }
            var vacunas = await response.Content.ReadFromJsonAsync<List<VacunaViewModel>>() ?? [];
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                vacunas = vacunas.Where(v => v.NombreVacuna.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (v.Descripcion?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }
            ViewBag.Busqueda = busqueda;
            return View(vacunas.OrderBy(v => v.NombreVacuna).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el catálogo de vacunas.");
            ViewBag.Error = "No se pudo conectar con el servicio de vacunas.";
            return View(new List<VacunaViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Vacunas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["VacunasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la vacuna.");
                return RedirectToAction(nameof(Index));
            }
            var vacuna = await response.Content.ReadFromJsonAsync<VacunaViewModel>();
            return vacuna is null ? NotFound() : View(vacuna);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la vacuna {IdVacuna}.", id);
            TempData["VacunasError"] = "No se pudo conectar con el servicio para cargar la vacuna.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public IActionResult Crear() => View("Formulario", new VacunaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Crear(VacunaViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Formulario", model);
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/Vacunas", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<VacunaViewModel>();
                TempData["VacunasExito"] = "La vacuna se registró correctamente.";
                return creada is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = creada.IdVacuna });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la vacuna. Comprueba que el nombre no esté duplicado."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar una vacuna.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Vacunas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["VacunasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la vacuna para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<VacunaViewModel>();
            return model is null ? NotFound() : View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la vacuna {IdVacuna} para editar.", id);
            TempData["VacunasError"] = "No se pudo conectar con el servicio para editar la vacuna.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Editar(int id, VacunaViewModel model)
    {
        model.IdVacuna = id;
        if (!ModelState.IsValid)
            return View("Formulario", model);
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/Vacunas/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["VacunasExito"] = "La vacuna se actualizó correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la vacuna."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar la vacuna {IdVacuna}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Vacunas/{id}");
            if (response.IsSuccessStatusCode)
                TempData["VacunasExito"] = "La vacuna se eliminó del catálogo.";
            else
            {
                TempData["VacunasError"] = response.StatusCode == HttpStatusCode.InternalServerError
                    ? "La vacuna no se pudo eliminar. Puede estar asociada a registros de niños. Desvincule primero esas aplicaciones."
                    : await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la vacuna.");
                _logger.LogWarning("La API rechazó la eliminación de vacuna {IdVacuna}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar la vacuna {IdVacuna}.", id);
            TempData["VacunasError"] = "No se pudo conectar con el servicio. La vacuna no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private static object CrearPayload(VacunaViewModel model) => new { model.NombreVacuna, model.Descripcion };
}
