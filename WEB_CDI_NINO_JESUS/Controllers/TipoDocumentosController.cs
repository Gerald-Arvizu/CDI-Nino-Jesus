using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class TipoDocumentosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<TipoDocumentosController> _logger;

    public TipoDocumentosController(IHttpClientFactory httpClientFactory, ILogger<TipoDocumentosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.TiposDocumentoVer)]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync("api/TipoDocumentos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los tipos de documentos.");
                return View(new List<TipoDocumentoViewModel>());
            }
            var types = await response.Content.ReadFromJsonAsync<List<TipoDocumentoViewModel>>() ?? [];
            if (!string.IsNullOrWhiteSpace(buscar))
                types = types.Where(t => t.NombreDocumento.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                    || (t.Descripcion?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            ViewBag.Buscar = buscar;
            return View(types.OrderBy(t => t.NombreDocumento).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudieron consultar los tipos de documentos.");
            ViewBag.Error = "No se pudo conectar con el servicio de tipos de documentos.";
            return View(new List<TipoDocumentoViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.TiposDocumentoVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/TipoDocumentos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el tipo de documento.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<TipoDocumentoViewModel>();
            return model is null ? NotFound() : View(model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar tipo de documento {IdTipoDocumento}.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio de tipos de documentos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.TiposDocumentoGestionar)]
    public IActionResult Crear() => View("Formulario", new TipoDocumentoViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> Crear(TipoDocumentoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PostAsJsonAsync("api/TipoDocumentos", CreatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<TipoDocumentoViewModel>();
                    TempData["DocumentosExito"] = "El tipo de documento se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdTipoDocumento });
                }
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el tipo de documento."));
                _logger.LogWarning("La API rechazó la creación de un tipo de documento. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar tipo de documento {NombreDocumento}.", model.NombreDocumento);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/TipoDocumentos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el tipo de documento para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<TipoDocumentoViewModel>();
            return model is null ? NotFound() : View("Formulario", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar tipo de documento {IdTipoDocumento} para editar.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio de tipos de documentos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> Editar(int id, TipoDocumentoViewModel model)
    {
        model.IdTipoDocumento = id;
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await _httpClientFactory.CreateClient("API").PutAsJsonAsync($"api/TipoDocumentos/{id}", UpdatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["DocumentosExito"] = "El tipo de documento se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el tipo de documento."));
                _logger.LogWarning("La API rechazó la actualización del tipo {IdTipoDocumento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar tipo de documento {IdTipoDocumento}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/TipoDocumentos/{id}");
            if (response.IsSuccessStatusCode) TempData["DocumentosExito"] = "El tipo de documento se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el tipo. Puede estar asociado a documentos existentes.");
                _logger.LogWarning("La API rechazó la eliminación del tipo de documento {IdTipoDocumento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar tipo de documento {IdTipoDocumento}.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio. El tipo no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private static object CreatePayload(TipoDocumentoViewModel model) => new
    {
        model.NombreDocumento, model.Descripcion, model.Obligatorio
    };

    private static object UpdatePayload(TipoDocumentoViewModel model) => new
    {
        model.IdTipoDocumento, model.NombreDocumento, model.Descripcion, model.Obligatorio
    };
}
