using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class CasasController : Controller
{
    private readonly IHttpClientFactory _clients;
    private readonly ILogger<CasasController> _logger;

    public CasasController(IHttpClientFactory clients, ILogger<CasasController> logger)
    {
        _clients = clients;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Index(int? idMatricula)
    {
        try
        {
            using var response = await _clients.CreateClient("API").GetAsync("api/Casas");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los datos de vivienda.");
                return View(new List<CasaViewModel>());
            }

            var casas = await response.Content.ReadFromJsonAsync<List<CasaViewModel>>() ?? [];
            if (idMatricula.HasValue) casas = casas.Where(casa => casa.IdMatricula == idMatricula.Value).ToList();
            ViewBag.IdMatricula = idMatricula;
            return View(casas.OrderBy(casa => casa.IdMatricula).ThenBy(casa => casa.IdCasa).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron consultar los datos de casa.");
            ViewBag.Error = "No se pudo conectar con el servicio de matrículas.";
            ViewBag.IdMatricula = idMatricula;
            return View(new List<CasaViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        try
        {
            using var response = await _clients.CreateClient("API").GetAsync($"api/Casas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["CasasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el registro de casa.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<CasaViewModel>();
            return model is null ? NotFound() : View(model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar la casa {IdCasa}.", id);
            TempData["CasasError"] = "No se pudo conectar con el servicio de matrículas.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public IActionResult Crear(int idMatricula) => View("Formulario", new CasaFormViewModel { IdMatricula = idMatricula });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Crear(CasaFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Formulario", model);
        try
        {
            using var response = await _clients.CreateClient("API").PostAsJsonAsync("api/Casas", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["CasasExito"] = "Los datos de casa se registraron correctamente.";
                return RedirectToAction("Detalle", "Matriculas", new { id = model.IdMatricula });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la información de casa."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar la casa asociada a matrícula {IdMatricula}.", model.IdMatricula);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            using var response = await _clients.CreateClient("API").GetAsync($"api/Casas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["CasasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el registro para editar.");
                return RedirectToAction(nameof(Index));
            }
            var casa = await response.Content.ReadFromJsonAsync<CasaViewModel>();
            return casa is null ? NotFound() : View("Formulario", new CasaFormViewModel
            {
                IdCasa = casa.IdCasa, IdMatricula = casa.IdMatricula, TipoCasa = casa.TipoCasa,
                TituloPropiedad = casa.TituloPropiedad, EstadoCasa = casa.EstadoCasa
            });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la casa {IdCasa} para editar.", id);
            TempData["CasasError"] = "No se pudo conectar con el servicio de matrículas.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Editar(int id, CasaFormViewModel model)
    {
        model.IdCasa = id;
        if (!ModelState.IsValid) return View("Formulario", model);
        try
        {
            using var response = await _clients.CreateClient("API").PutAsJsonAsync($"api/Casas/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["CasasExito"] = "Los datos de casa se actualizaron correctamente.";
                return RedirectToAction("Detalle", "Matriculas", new { id = model.IdMatricula });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la información de casa."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar la casa {IdCasa}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Eliminar(int id, int idMatricula)
    {
        try
        {
            using var response = await _clients.CreateClient("API").DeleteAsync($"api/Casas/{id}");
            if (response.IsSuccessStatusCode) TempData["CasasExito"] = "El registro de casa se eliminó correctamente.";
            else TempData["CasasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el registro de casa.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar la casa {IdCasa}.", id);
            TempData["CasasError"] = "No se pudo conectar con el servicio. El registro no se eliminó.";
        }
        return RedirectToAction("Detalle", "Matriculas", new { id = idMatricula });
    }

    private static object CrearPayload(CasaFormViewModel model) => new
    {
        model.IdCasa, model.IdMatricula, model.TipoCasa, model.TituloPropiedad, model.EstadoCasa
    };
}
