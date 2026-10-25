using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class ContactosEmergenciaController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ContactosEmergenciaController> _logger;

    public ContactosEmergenciaController(IHttpClientFactory httpClientFactory, ILogger<ContactosEmergenciaController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaGestionar)]
    public async Task<IActionResult> Crear(int idNino, int idMatricula)
    {
        var model = new ContactoEmergenciaViewModel { IdNino = idNino, IdMatricula = idMatricula };
        if (!await CargarMatriculasDelNinoAsync(model))
            return RedirectToAction("Detalle", "Ninos", new { id = idNino });

        if (!model.Matriculas.Any(m => m.Value == idMatricula.ToString()))
            return NotFound();
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaGestionar)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Crear(ContactoEmergenciaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarMatriculasDelNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (!await MatriculaPerteneceAlNinoAsync(client, model.IdNino, model.IdMatricula))
            {
                ModelState.AddModelError(nameof(model.IdMatricula), "Seleccione una matrícula perteneciente a este niño.");
                await CargarMatriculasDelNinoAsync(model);
                return View("Formulario", model);
            }

            using var response = await client.PostAsJsonAsync("api/ContactosEmergencia", CrearPayload(model, incluirId: false));
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El contacto de emergencia se registró correctamente.";
                return RedirectToAction("Detalle", "Ninos", new { id = model.IdNino });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el contacto de emergencia."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo registrar un contacto de emergencia para el niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarMatriculasDelNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaVer)]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaGestionar)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Editar(int idNino, int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var contacto = await ObtenerContactoAsync(client, id);
            if (contacto is null)
                return NotFound();
            if (!await MatriculaPerteneceAlNinoAsync(client, idNino, contacto.IdMatricula))
                return NotFound();

            contacto.IdNino = idNino;
            if (!await CargarMatriculasDelNinoAsync(contacto))
                return RedirectToAction("Detalle", "Ninos", new { id = idNino });
            return View("Formulario", contacto);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el contacto de emergencia {IdContacto}.", id);
            TempData["NinosError"] = "No se pudo conectar con el servicio para cargar el contacto.";
            return RedirectToAction("Detalle", "Ninos", new { id = idNino });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaVer)]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaGestionar)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Editar(int idNino, int id, ContactoEmergenciaViewModel model)
    {
        model.IdContacto = id;
        model.IdNino = idNino;
        if (!ModelState.IsValid)
        {
            await CargarMatriculasDelNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var actual = await ObtenerContactoAsync(client, id);
            if (actual is null || !await MatriculaPerteneceAlNinoAsync(client, idNino, actual.IdMatricula))
                return NotFound();
            if (!await MatriculaPerteneceAlNinoAsync(client, idNino, model.IdMatricula))
            {
                ModelState.AddModelError(nameof(model.IdMatricula), "Seleccione una matrícula perteneciente a este niño.");
                await CargarMatriculasDelNinoAsync(model);
                return View("Formulario", model);
            }

            using var response = await client.PutAsJsonAsync($"api/ContactosEmergencia/{id}", CrearPayload(model, incluirId: true));
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El contacto de emergencia se actualizó correctamente.";
                return RedirectToAction("Detalle", "Ninos", new { id = idNino });
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el contacto de emergencia."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo actualizar el contacto de emergencia {IdContacto}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarMatriculasDelNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaVer)]
    [Authorize(Policy = WebPermissions.ContactosEmergenciaGestionar)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Eliminar(int idNino, int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var contacto = await ObtenerContactoAsync(client, id);
            if (contacto is null || !await MatriculaPerteneceAlNinoAsync(client, idNino, contacto.IdMatricula))
                return NotFound();

            using var response = await client.DeleteAsync($"api/ContactosEmergencia/{id}");
            if (response.IsSuccessStatusCode)
                TempData["NinosExito"] = "El contacto de emergencia se eliminó correctamente.";
            else
                TempData["NinosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el contacto de emergencia.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo eliminar el contacto de emergencia {IdContacto}.", id);
            TempData["NinosError"] = "No se pudo conectar con el servicio. El contacto no se eliminó desde la WEB.";
        }

        return RedirectToAction("Detalle", "Ninos", new { id = idNino });
    }

    private async Task<bool> CargarMatriculasDelNinoAsync(ContactoEmergenciaViewModel model)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Matriculas");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las matrículas del niño."));
                model.Matriculas = [];
                return false;
            }

            var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            model.Matriculas = matriculas
                .Where(m => m.IdNino == model.IdNino)
                .OrderByDescending(m => m.FechaMatricula)
                .Select(m => new SelectListItem
                {
                    Value = m.IdMatricula.ToString(),
                    Text = $"Matrícula #{m.IdMatricula} · {m.FechaMatricula:dd/MM/yyyy}" +
                        (string.IsNullOrWhiteSpace(m.AreaCdi) ? string.Empty : $" · {m.AreaCdi}"),
                    Selected = m.IdMatricula == model.IdMatricula
                })
                .ToList();
            if (model.Matriculas.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "El niño no tiene una matrícula a la que asociar un contacto de emergencia.");
                return false;
            }

            return true;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar las matrículas del niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio para cargar las matrículas.");
            model.Matriculas = [];
            return false;
        }
    }

    private async Task<bool> MatriculaPerteneceAlNinoAsync(HttpClient client, int idNino, int idMatricula)
    {
        using var response = await client.GetAsync("api/Matriculas");
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("No se pudo verificar la matrícula del niño.");
        var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
        return matriculas.Any(m => m.IdMatricula == idMatricula && m.IdNino == idNino);
    }

    private async Task<ContactoEmergenciaViewModel?> ObtenerContactoAsync(HttpClient client, int id)
    {
        using var response = await client.GetAsync($"api/ContactosEmergencia/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("No se pudo consultar el contacto de emergencia.");
        return await response.Content.ReadFromJsonAsync<ContactoEmergenciaViewModel>();
    }

    private static object CrearPayload(ContactoEmergenciaViewModel model, bool incluirId)
    {
        var payload = new Dictionary<string, object?>
        {
            [nameof(model.IdMatricula)] = model.IdMatricula,
            [nameof(model.NombreContacto)] = model.NombreContacto,
            [nameof(model.ApellidoContacto)] = model.ApellidoContacto,
            [nameof(model.Parentesco)] = model.Parentesco,
            [nameof(model.Celular)] = model.Celular,
            [nameof(model.Direccion)] = model.Direccion,
            [nameof(model.EsContactoPrincipal)] = model.EsContactoPrincipal
        };
        if (incluirId)
            payload[nameof(model.IdContacto)] = model.IdContacto;
        return payload;
    }
}
