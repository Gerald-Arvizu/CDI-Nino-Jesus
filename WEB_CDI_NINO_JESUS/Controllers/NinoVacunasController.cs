using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class NinoVacunasController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<NinoVacunasController> _logger;

    public NinoVacunasController(IHttpClientFactory httpClientFactory, ILogger<NinoVacunasController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    public async Task<IActionResult> Index(int idNino, string? busqueda, string? aplicada)
    {
        var model = new NinoVacunasIndexViewModel { IdNino = idNino, Busqueda = busqueda, Aplicada = aplicada is "si" or "no" ? aplicada : null };
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            model.NombreNino = await NombreNinoAsync(client, idNino);
            using var registrosResponse = await client.GetAsync("api/NinoVacunas");
            using var vacunasResponse = await client.GetAsync("api/Vacunas");
            if (!registrosResponse.IsSuccessStatusCode || !vacunasResponse.IsSuccessStatusCode)
            {
                var failed = !registrosResponse.IsSuccessStatusCode ? registrosResponse : vacunasResponse;
                model.Error = await ApiResponseHelper.ErrorMessageAsync(failed, "No se pudo cargar la información de vacunación.");
                return View(model);
            }

            var registros = await registrosResponse.Content.ReadFromJsonAsync<List<NinoVacunaViewModel>>() ?? [];
            var vacunas = await vacunasResponse.Content.ReadFromJsonAsync<List<VacunaViewModel>>() ?? [];
            var porId = vacunas.ToDictionary(v => v.IdVacuna);
            model.Registros = registros.Where(r => r.IdNino == idNino)
                .Select(r =>
                {
                    if (porId.TryGetValue(r.IdVacuna, out var vacuna))
                    {
                        r.NombreVacuna = vacuna.NombreVacuna;
                        r.DescripcionVacuna = vacuna.Descripcion;
                    }
                    return r;
                }).OrderBy(r => r.NombreVacuna).ToList();

            if (model.Aplicada == "si")
                model.Registros = model.Registros.Where(r => r.Aplicada).ToList();
            else if (model.Aplicada == "no")
                model.Registros = model.Registros.Where(r => !r.Aplicada).ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                model.Registros = model.Registros.Where(r =>
                    (model.NombreNino?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.NombreVacuna?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.DescripcionVacuna?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    r.IdVacuna.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar las vacunas del niño {IdNino}.", idNino);
            model.Error = "No se pudo conectar con el servicio de vacunación.";
        }
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Crear(int idNino)
    {
        var model = new NinoVacunaViewModel { IdNino = idNino };
        await CargarCatalogoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Crear(int idNino, NinoVacunaViewModel model)
    {
        model.IdNino = idNino;
        if (!ModelState.IsValid)
        {
            await CargarCatalogoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/NinoVacunas", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["VacunasExito"] = "El registro de vacunación se guardó correctamente.";
                return RedirectToAction(nameof(Index), new { idNino });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la vacuna para este niño."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar la vacuna {IdVacuna} para el niño {IdNino}.", model.IdVacuna, idNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        await CargarCatalogoAsync(model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Editar(int idNino, int idVacuna, int numeroDosis = 1)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var model = await ObtenerRegistroAsync(client, idNino, idVacuna, numeroDosis);
            if (model is null)
                return NotFound();
            await CargarCatalogoAsync(model);
            return View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la vacunación de niño {IdNino}, vacuna {IdVacuna}.", idNino, idVacuna);
            TempData["VacunasError"] = exception is HttpRequestException apiError
                ? MensajeAutorizacion(apiError, "No se pudo cargar el registro de vacunación.")
                : "No se pudo cargar el registro de vacunación.";
            return RedirectToAction(nameof(Index), new { idNino });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Editar(int idNino, int idVacuna, NinoVacunaViewModel model, int numeroDosis = 1)
    {
        model.IdNino = idNino;
        model.IdVacuna = idVacuna;
        model.NumeroDosis = numeroDosis;
        if (!ModelState.IsValid)
        {
            await CargarCatalogoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var actual = await ObtenerRegistroAsync(client, idNino, idVacuna, numeroDosis);
            if (actual is null)
                return NotFound();
            var endpoint = numeroDosis == 1 ? $"api/NinoVacunas/{idNino}/{idVacuna}" : $"api/NinoVacunas/{idNino}/{idVacuna}/dosis/{numeroDosis}";
            using var response = await client.PutAsJsonAsync(endpoint, CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["VacunasExito"] = "El registro de vacunación se actualizó correctamente.";
                return RedirectToAction(nameof(Index), new { idNino });
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el registro de vacunación."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo actualizar la vacunación de niño {IdNino}, vacuna {IdVacuna}.", idNino, idVacuna);
            ModelState.AddModelError(string.Empty, exception is HttpRequestException apiError
                ? MensajeAutorizacion(apiError, "No se pudo conectar con el servicio. Los datos se conservaron.")
                : "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        await CargarCatalogoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.VacunasVer)]
    [Authorize(Policy = WebPermissions.VacunasGestionar)]
    public async Task<IActionResult> Eliminar(int idNino, int idVacuna, int numeroDosis = 1)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (await ObtenerRegistroAsync(client, idNino, idVacuna, numeroDosis) is null)
                return NotFound();
            var endpoint = numeroDosis == 1 ? $"api/NinoVacunas/{idNino}/{idVacuna}" : $"api/NinoVacunas/{idNino}/{idVacuna}/dosis/{numeroDosis}";
            using var response = await client.DeleteAsync(endpoint);
            if (response.IsSuccessStatusCode)
                TempData["VacunasExito"] = "La asociación de vacuna se eliminó; el registro del catálogo se conservó.";
            else
                TempData["VacunasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la asociación de vacuna.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo desvincular la vacuna {IdVacuna} del niño {IdNino}.", idVacuna, idNino);
            TempData["VacunasError"] = exception is HttpRequestException apiError
                ? MensajeAutorizacion(apiError, "No se pudo conectar con el servicio. La asociación no se modificó.")
                : "No se pudo conectar con el servicio. La asociación no se modificó.";
        }
        return RedirectToAction(nameof(Index), new { idNino });
    }

    private async Task CargarCatalogoAsync(NinoVacunaViewModel model)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync("api/Vacunas");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el catálogo de vacunas."));
                model.Vacunas = [];
                return;
            }
            var vacunas = await response.Content.ReadFromJsonAsync<List<VacunaViewModel>>() ?? [];
            model.Vacunas = vacunas.OrderBy(v => v.NombreVacuna).Select(v => new SelectListItem
            {
                Value = v.IdVacuna.ToString(),
                Text = v.NombreVacuna,
                Selected = v.IdVacuna == model.IdVacuna
            }).ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el catálogo para un registro de vacunación.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el catálogo de vacunas.");
            model.Vacunas = [];
        }
    }

    private async Task<NinoVacunaViewModel?> ObtenerRegistroAsync(HttpClient client, int idNino, int idVacuna, int numeroDosis = 1)
    {
        var endpoint = numeroDosis == 1 ? $"api/NinoVacunas/{idNino}/{idVacuna}" : $"api/NinoVacunas/{idNino}/{idVacuna}/dosis/{numeroDosis}";
        using var response = await client.GetAsync(endpoint);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el registro de vacunación."));
        var registro = await response.Content.ReadFromJsonAsync<NinoVacunaViewModel>();
        return registro?.IdNino == idNino && registro.IdVacuna == idVacuna ? registro : null;
    }

    private async Task<string?> NombreNinoAsync(HttpClient client, int idNino)
    {
        if (!User.HasPermission(WebPermissions.NinosVer))
            return $"Niño #{idNino}";
        using var response = await client.GetAsync($"api/Ninos/{idNino}");
        if (!response.IsSuccessStatusCode)
            return $"Niño #{idNino}";
        var nino = await response.Content.ReadFromJsonAsync<NinoViewModel>();
        return nino is null ? $"Niño #{idNino}" : $"{nino.NombreNino} {nino.ApellidoNino}";
    }

    private static object CrearPayload(NinoVacunaViewModel model) => new
    {
        model.IdNino,
        model.IdVacuna,
        model.NumeroDosis,
        model.Aplicada,
        model.FechaAplicacion,
        model.Observacion
    };

    private static string MensajeAutorizacion(HttpRequestException exception, string fallback) =>
        exception.Message.Contains("no pudo autenticar", StringComparison.OrdinalIgnoreCase) ||
        exception.Message.Contains("no tienes permiso", StringComparison.OrdinalIgnoreCase)
            ? exception.Message
            : fallback;
}
