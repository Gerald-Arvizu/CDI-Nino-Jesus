using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class SaludController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<SaludController> _logger;

    public SaludController(IHttpClientFactory httpClientFactory, ILogger<SaludController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.SaludVer)]
    public async Task<IActionResult> Index(string? busqueda)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Saluds");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los registros de salud.");
                return View(new List<SaludViewModel>());
            }

            var registros = await response.Content.ReadFromJsonAsync<List<SaludViewModel>>() ?? [];
            var ninos = await CargarNinosAsync(client);
            var porId = ninos.ToDictionary(n => n.IdNino);
            foreach (var registro in registros)
                registro.NombreNino = porId.TryGetValue(registro.IdNino, out var nino)
                    ? $"{nino.NombreNino} {nino.ApellidoNino}"
                    : $"Niño #{registro.IdNino}";

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                registros = registros.Where(r =>
                    r.NombreNino!.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.IdNino.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.IdSalud.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ViewBag.Busqueda = busqueda;
            return View(registros.OrderBy(r => r.NombreNino).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el expediente de salud.");
            ViewBag.Error = "No se pudo conectar con el servicio de salud.";
            return View(new List<SaludViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.SaludVer)]
    public async Task<IActionResult> Detalle(int idNino)
    {
        var model = new SaludDetalleViewModel { IdNino = idNino };
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var nino = await ObtenerNinoAsync(client, idNino);
            model.NombreNino = nino is null ? $"Niño #{idNino}" : $"{nino.NombreNino} {nino.ApellidoNino}";
            using var response = await client.GetAsync("api/Saluds");
            if (!response.IsSuccessStatusCode)
                model.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el expediente de salud.");
            else
                model.Salud = (await response.Content.ReadFromJsonAsync<List<SaludViewModel>>() ?? [])
                    .FirstOrDefault(s => s.IdNino == idNino);
            return View(model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la salud del niño {IdNino}.", idNino);
            model.Error = "No se pudo conectar con el servicio de salud.";
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.SaludVer)]
    [Authorize(Policy = WebPermissions.SaludGestionar)]
    public async Task<IActionResult> Crear(int idNino)
    {
        var model = new SaludViewModel { IdNino = idNino };
        if (await YaExisteExpedienteAsync(model, _httpClientFactory.CreateClient("API")))
        {
            TempData["SaludError"] = "Este niño ya tiene un expediente de salud. Puede editarlo desde su detalle.";
            return RedirectToAction(nameof(Detalle), new { idNino });
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.SaludVer)]
    [Authorize(Policy = WebPermissions.SaludGestionar)]
    public async Task<IActionResult> Crear(int idNino, SaludViewModel model)
    {
        model.IdNino = idNino;
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (await YaExisteExpedienteAsync(model, client))
            {
                ModelState.AddModelError(string.Empty, "Este niño ya tiene un expediente de salud.");
                return View("Formulario", model);
            }
            if (!ModelState.IsValid)
                return View("Formulario", model);

            using var response = await client.PostAsJsonAsync("api/Saluds", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["SaludExito"] = "La información de salud se registró correctamente.";
                return RedirectToAction(nameof(Detalle), new { idNino = model.IdNino });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el expediente de salud."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo registrar la salud del niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.SaludVer)]
    [Authorize(Policy = WebPermissions.SaludGestionar)]
    public async Task<IActionResult> Editar(int idNino, int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var salud = await ObtenerSaludAsync(client, id);
            if (salud is null || salud.IdNino != idNino)
                return NotFound();
            return View("Formulario", salud);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el expediente de salud {IdSalud}.", id);
            TempData["SaludError"] = exception is HttpRequestException && !string.IsNullOrWhiteSpace(exception.Message)
                ? exception.Message
                : "No se pudo cargar la información para editar.";
            return RedirectToAction(nameof(Detalle), new { idNino });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.SaludVer)]
    [Authorize(Policy = WebPermissions.SaludGestionar)]
    public async Task<IActionResult> Editar(int idNino, int id, SaludViewModel model)
    {
        model.IdSalud = id;
        model.IdNino = idNino;
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var actual = await ObtenerSaludAsync(client, id);
            if (actual is null || actual.IdNino != idNino)
                return NotFound();
            using var response = await client.PutAsJsonAsync($"api/Saluds/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["SaludExito"] = "La información de salud se actualizó correctamente.";
                return RedirectToAction(nameof(Detalle), new { idNino });
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la información de salud."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo actualizar la salud del niño {IdNino}.", idNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.SaludVer)]
    [Authorize(Policy = WebPermissions.SaludGestionar)]
    public async Task<IActionResult> Eliminar(int idNino, int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var actual = await ObtenerSaludAsync(client, id);
            if (actual is null || actual.IdNino != idNino)
                return NotFound();
            using var response = await client.DeleteAsync($"api/Saluds/{id}");
            if (response.IsSuccessStatusCode)
                TempData["SaludExito"] = "El expediente de salud se eliminó correctamente.";
            else
                TempData["SaludError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el expediente de salud.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo eliminar el expediente de salud {IdSalud}.", id);
            TempData["SaludError"] = exception is HttpRequestException && !string.IsNullOrWhiteSpace(exception.Message)
                ? exception.Message
                : "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Detalle), new { idNino });
    }

    private async Task<bool> YaExisteExpedienteAsync(SaludViewModel model, HttpClient client)
    {
        using var response = await client.GetAsync("api/Saluds");
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo verificar si el niño ya tiene un expediente."));
            return false;
        }
        var saluds = await response.Content.ReadFromJsonAsync<List<SaludViewModel>>() ?? [];
        return saluds.Any(s => s.IdNino == model.IdNino);
    }

    private async Task<SaludViewModel?> ObtenerSaludAsync(HttpClient client, int id)
    {
        using var response = await client.GetAsync($"api/Saluds/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el expediente de salud."));
        return await response.Content.ReadFromJsonAsync<SaludViewModel>();
    }

    private async Task<NinoViewModel?> ObtenerNinoAsync(HttpClient client, int idNino)
    {
        if (!User.HasPermission(WebPermissions.NinosVer))
            return null;
        using var response = await client.GetAsync($"api/Ninos/{idNino}");
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<NinoViewModel>();
    }

    private async Task<List<NinoViewModel>> CargarNinosAsync(HttpClient client)
    {
        if (!User.HasPermission(WebPermissions.NinosVer))
            return [];
        using var response = await client.GetAsync("api/Ninos");
        if (!response.IsSuccessStatusCode)
            return [];
        return await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
    }

    private static object CrearPayload(SaludViewModel model) => new
    {
        model.IdNino,
        model.NacimientoTermino,
        model.TipoParto,
        model.LloroAlNacer,
        model.Enfermedades,
        model.Alergias,
        model.TipoAlergia,
        model.Discapacidad,
        model.TipoDiscapacidad,
        model.CuidadosEnfermedad,
        model.Observaciones
    };
}
