using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class ColoresController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ColoresController> _logger;

    public ColoresController(IHttpClientFactory httpClientFactory, ILogger<ColoresController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosVer)]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync("api/Colores");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los colores.");
                return View("~/Views/Inventario/Colores.cshtml", new List<ColorInventarioViewModel>());
            }
            var colors = await response.Content.ReadFromJsonAsync<List<ColorInventarioViewModel>>() ?? [];
            if (!string.IsNullOrWhiteSpace(buscar))
                colors = colors.Where(c => c.NombreColor.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
            ViewBag.Buscar = buscar;
            return View("~/Views/Inventario/Colores.cshtml", colors.OrderBy(c => c.NombreColor).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudieron consultar los colores del inventario.");
            ViewBag.Error = "No se pudo conectar con el servicio de colores.";
            return View("~/Views/Inventario/Colores.cshtml", new List<ColorInventarioViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Colores/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el color.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<ColorInventarioViewModel>();
            return model is null ? NotFound() : View("~/Views/Inventario/ColorDetalle.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar el color {IdColor}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de colores.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public IActionResult Crear() => View("~/Views/Inventario/ColorFormulario.cshtml", new ColorInventarioViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Crear(ColorInventarioViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PostAsJsonAsync("api/Colores", new { model.NombreColor });
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<ColorInventarioViewModel>();
                    TempData["InventarioExito"] = "El color se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdColor });
                }
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el color."));
                _logger.LogWarning("La API rechazó el registro de color. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar el color {NombreColor}.", model.NombreColor);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("~/Views/Inventario/ColorFormulario.cshtml", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Colores/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el color para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<ColorInventarioViewModel>();
            return model is null ? NotFound() : View("~/Views/Inventario/ColorFormulario.cshtml", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el color {IdColor} para editar.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio de colores.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Editar(int id, ColorInventarioViewModel model)
    {
        model.IdColor = id;
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PutAsJsonAsync($"api/Colores/{id}", new { model.IdColor, model.NombreColor });
                if (response.IsSuccessStatusCode)
                {
                    TempData["InventarioExito"] = "El color se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el color."));
                _logger.LogWarning("La API rechazó la actualización del color {IdColor}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar el color {IdColor}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("~/Views/Inventario/ColorFormulario.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ProductosGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/Colores/{id}");
            if (response.IsSuccessStatusCode) TempData["InventarioExito"] = "El color se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["InventarioError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el color. Puede tener productos asociados.");
                _logger.LogWarning("La API rechazó la eliminación del color {IdColor}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar el color {IdColor}.", id);
            TempData["InventarioError"] = "No se pudo conectar con el servicio. El color no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }
}
