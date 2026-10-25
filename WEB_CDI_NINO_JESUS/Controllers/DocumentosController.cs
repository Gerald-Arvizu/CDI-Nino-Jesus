using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

[Authorize]
public sealed class DocumentosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DocumentosController> _logger;

    public DocumentosController(IHttpClientFactory httpClientFactory, ILogger<DocumentosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Inicio()
    {
        var canView = User.HasAnyPermission(new[] { WebPermissions.DocumentosVer, WebPermissions.TiposDocumentoVer });
        return canView ? View() : Forbid();
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.DocumentosVer)]
    public async Task<IActionResult> Index(string? buscar, string? entregado, int? idTipoDocumento, int? idMatricula)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Documentos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los documentos.");
                return View(new List<DocumentoViewModel>());
            }

            var documents = await response.Content.ReadFromJsonAsync<List<DocumentoViewModel>>() ?? [];
            var types = await CargarTiposAsync(client);
            if (types is not null)
            {
                var names = types.ToDictionary(t => t.IdTipoDocumento, t => t.NombreDocumento);
                foreach (var document in documents)
                    document.NombreTipoDocumento = names.GetValueOrDefault(document.IdTipoDocumento);
                ViewBag.TiposDocumento = types.OrderBy(t => t.NombreDocumento).ToList();
            }
            else ViewBag.TiposDocumento = new List<TipoDocumentoViewModel>();

            if (User.HasPermission(WebPermissions.MatriculasVer) && User.HasPermission(WebPermissions.NinosVer))
            {
                using var matriculasResponse = await client.GetAsync("api/Matriculas");
                using var ninosResponse = await client.GetAsync("api/Ninos");
                if (matriculasResponse.IsSuccessStatusCode && ninosResponse.IsSuccessStatusCode)
                {
                    var matriculas = await matriculasResponse.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
                    var ninos = await ninosResponse.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
                    var ninosPorId = ninos.ToDictionary(n => n.IdNino);
                    var matriculasPorId = matriculas.ToDictionary(m => m.IdMatricula);
                    foreach (var document in documents)
                    {
                        if (matriculasPorId.TryGetValue(document.IdMatricula, out var matricula) &&
                            ninosPorId.TryGetValue(matricula.IdNino, out var nino))
                            document.NombreNino = $"{nino.NombreNino} {nino.ApellidoNino}";
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var term = buscar.Trim();
                documents = documents.Where(d => d.IdDocumento.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                    || d.IdMatricula.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                    || (d.NombreNino?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (d.NombreTipoDocumento?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }
            if (entregado == "si") documents = documents.Where(d => d.Entregado).ToList();
            else if (entregado == "no") documents = documents.Where(d => !d.Entregado).ToList();
            if (idTipoDocumento.HasValue) documents = documents.Where(d => d.IdTipoDocumento == idTipoDocumento.Value).ToList();
            if (idMatricula.HasValue) documents = documents.Where(d => d.IdMatricula == idMatricula.Value).ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Entregado = entregado;
            ViewBag.IdTipoDocumento = idTipoDocumento;
            ViewBag.IdMatricula = idMatricula;
            return View(documents.OrderByDescending(d => d.IdDocumento).ToList());
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudieron consultar los documentos.");
            ViewBag.Error = "No se pudo conectar con el servicio de documentos.";
            return View(new List<DocumentoViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.DocumentosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Documentos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el documento.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<DocumentoViewModel>();
            if (model is null) return NotFound();
            await CargarNombreTipoAsync(client, model);
            return View(model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar el documento {IdDocumento}.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio de documentos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.DocumentosGestionar)]
    public async Task<IActionResult> Crear(int? idMatricula = null)
    {
        var model = new DocumentoViewModel { IdMatricula = idMatricula ?? 0 };
        await CargarOpcionesAsync(_httpClientFactory.CreateClient("API"), model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.DocumentosGestionar)]
    public async Task<IActionResult> Crear(DocumentoViewModel model)
    {
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PostAsJsonAsync("api/Documentos", CreatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<DocumentoViewModel>();
                    TempData["DocumentosExito"] = "El documento se registró correctamente.";
                    return created is null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detalle), new { id = created.IdDocumento });
                }
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el documento."));
                _logger.LogWarning("La API rechazó el registro de un documento. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "No se pudo registrar documento para matrícula {IdMatricula}.", model.IdMatricula);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        await CargarOpcionesAsync(client, model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.DocumentosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Documentos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el documento para editar.");
                return RedirectToAction(nameof(Index));
            }
            var model = await response.Content.ReadFromJsonAsync<DocumentoViewModel>();
            if (model is null) return NotFound();
            await CargarOpcionesAsync(client, model);
            return View("Formulario", model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el documento {IdDocumento} para editar.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio de documentos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.DocumentosGestionar)]
    public async Task<IActionResult> Editar(int id, DocumentoViewModel model)
    {
        model.IdDocumento = id;
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PutAsJsonAsync($"api/Documentos/{id}", UpdatePayload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["DocumentosExito"] = "El documento se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el documento."));
                _logger.LogWarning("La API rechazó la actualización del documento {IdDocumento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar el documento {IdDocumento}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }
        await CargarOpcionesAsync(client, model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.DocumentosGestionar)]
    public async Task<IActionResult> Eliminar(int id, int? idMatricula = null)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/Documentos/{id}");
            if (response.IsSuccessStatusCode) TempData["DocumentosExito"] = "El documento se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            else
            {
                TempData["DocumentosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el documento.");
                _logger.LogWarning("La API rechazó la eliminación del documento {IdDocumento}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo eliminar el documento {IdDocumento}.", id);
            TempData["DocumentosError"] = "No se pudo conectar con el servicio. El documento no se eliminó desde la WEB.";
        }
        return idMatricula.HasValue
            ? RedirectToAction(nameof(Index), new { idMatricula })
            : RedirectToAction(nameof(Index));
    }

    private async Task CargarOpcionesAsync(HttpClient client, DocumentoViewModel model)
    {
        model.Matriculas = [];
        model.TiposDocumento = [];
        if (User.HasPermission(WebPermissions.MatriculasVer))
        {
            try
            {
                using var response = await client.GetAsync("api/Matriculas");
                if (response.IsSuccessStatusCode)
                {
                    var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
                    model.Matriculas = matriculas.OrderByDescending(m => m.FechaMatricula).ThenBy(m => m.IdMatricula)
                        .Select(m => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                        {
                            Value = m.IdMatricula.ToString(),
                            Text = $"Matrícula #{m.IdMatricula} · Niño #{m.IdNino}",
                            Selected = m.IdMatricula == model.IdMatricula
                        }).ToList();
                    model.PuedeSeleccionarMatricula = true;
                }
                else ViewBag.AdvertenciaMatriculas = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar matrículas; puede introducir el identificador manualmente.");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogWarning(ex, "No se pudieron cargar matrículas para el formulario de documentos.");
                ViewBag.AdvertenciaMatriculas = "No se pudo consultar el listado de matrículas; puede introducir el identificador manualmente.";
            }
        }
        else ViewBag.AdvertenciaMatriculas = "Tu perfil no puede consultar la lista de matrículas; introduce su identificador. La API validará que exista.";

        if (User.HasPermission(WebPermissions.TiposDocumentoVer))
        {
            var types = await CargarTiposAsync(client);
            if (types is not null)
            {
                model.TiposDocumento = types.OrderBy(t => t.NombreDocumento)
                    .Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = t.IdTipoDocumento.ToString(),
                        Text = t.NombreDocumento,
                        Selected = t.IdTipoDocumento == model.IdTipoDocumento
                    }).ToList();
                model.PuedeSeleccionarTipoDocumento = true;
            }
            else ViewBag.AdvertenciaTipos = "No se pudo cargar el catálogo de tipos; puede introducir el identificador manualmente.";
        }
        else ViewBag.AdvertenciaTipos = "Tu perfil no puede consultar los tipos; introduce su identificador. La API validará que exista.";
    }

    private async Task<List<TipoDocumentoViewModel>?> CargarTiposAsync(HttpClient client)
    {
        if (!User.HasPermission(WebPermissions.TiposDocumentoVer)) return null;
        try
        {
            using var response = await client.GetAsync("api/TipoDocumentos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.AdvertenciaTipos = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el catálogo de tipos de documentos.");
                return null;
            }
            return await response.Content.ReadFromJsonAsync<List<TipoDocumentoViewModel>>() ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudo cargar el catálogo de tipos de documentos.");
            ViewBag.AdvertenciaTipos = "No se pudo conectar con el servicio de tipos de documentos.";
            return null;
        }
    }

    private async Task CargarNombreTipoAsync(HttpClient client, DocumentoViewModel model)
    {
        var types = await CargarTiposAsync(client);
        model.NombreTipoDocumento = types?.FirstOrDefault(t => t.IdTipoDocumento == model.IdTipoDocumento)?.NombreDocumento;
    }

    private static object CreatePayload(DocumentoViewModel model) => new
    {
        model.IdMatricula, model.IdTipoDocumento, model.Entregado, model.FechaEntrega, model.Observacion
    };

    private static object UpdatePayload(DocumentoViewModel model) => new
    {
        model.IdDocumento, model.IdMatricula, model.IdTipoDocumento,
        model.Entregado, model.FechaEntrega, model.Observacion
    };
}
