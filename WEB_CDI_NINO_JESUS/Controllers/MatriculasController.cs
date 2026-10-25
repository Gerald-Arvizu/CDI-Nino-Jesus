using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class MatriculasController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<MatriculasController> _logger;

    public MatriculasController(IHttpClientFactory httpClientFactory, ILogger<MatriculasController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Index(string? busqueda, int? idNino)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Matriculas");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las matrículas.");
                return View(new List<MatriculaViewModel>());
            }

            var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            var ninos = await CargarNinosAsync(client);
            var ninosPorId = ninos.ToDictionary(n => n.IdNino);
            foreach (var matricula in matriculas)
                matricula.NombreNino = ninosPorId.TryGetValue(matricula.IdNino, out var nino)
                    ? $"{nino.NombreNino} {nino.ApellidoNino}"
                    : $"Niño #{matricula.IdNino}";

            if (idNino.HasValue)
                matriculas = matriculas.Where(m => m.IdNino == idNino.Value).ToList();
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                matriculas = matriculas.Where(m =>
                    m.NombreNino!.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    m.IdMatricula.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (m.AreaCdi?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (m.Nivel?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            ViewBag.Busqueda = busqueda;
            ViewBag.IdNino = idNino;
            return View(matriculas.OrderByDescending(m => m.FechaMatricula).ThenBy(m => m.IdMatricula).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el listado de matrículas.");
            ViewBag.Error = "No se pudo conectar con el servicio de matrículas.";
            return View(new List<MatriculaViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Matriculas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["MatriculasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la matrícula.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
            if (model is null)
                return NotFound();

            var nino = (await CargarNinosAsync(client)).FirstOrDefault(n => n.IdNino == model.IdNino);
            model.NombreNino = nino is null ? $"Niño #{model.IdNino}" : $"{nino.NombreNino} {nino.ApellidoNino}";
            var detalle = new MatriculaDetalleViewModel { Matricula = model };
            await CargarResponsablesAsync(client, detalle);
            await CargarDocumentosAsync(client, detalle);
            await CargarCasasAsync(client, detalle);
            return View(detalle);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la matrícula {IdMatricula}.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio para cargar la matrícula.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Crear(int? idNino = null)
    {
        var model = new MatriculaViewModel { FechaMatricula = DateOnly.FromDateTime(DateTime.Today), IdNino = idNino ?? 0 };
        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Crear(MatriculaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/Matriculas", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
                TempData["MatriculasExito"] = "La matrícula se registró correctamente.";
                if (creada is not null)
                    return RedirectToAction(nameof(Detalle), new { id = creada.IdMatricula });
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la matrícula."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar la matrícula del niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Matriculas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["MatriculasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la matrícula para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
            if (model is null)
                return NotFound();
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la matrícula {IdMatricula} para editar.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio para editar la matrícula.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Editar(int id, MatriculaViewModel model)
    {
        model.IdMatricula = id;
        if (!ModelState.IsValid)
        {
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/Matriculas/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["MatriculasExito"] = "La matrícula se actualizó correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la matrícula."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar la matrícula {IdMatricula}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Matriculas/{id}");
            if (response.IsSuccessStatusCode)
                TempData["MatriculasExito"] = "La matrícula se eliminó correctamente.";
            else
            {
                TempData["MatriculasError"] = response.StatusCode == HttpStatusCode.InternalServerError
                    ? "No se pudo eliminar la matrícula. Puede tener responsables, contactos u otros datos asociados."
                    : await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la matrícula.");
                _logger.LogWarning("La API rechazó la eliminación de la matrícula {IdMatricula}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar la matrícula {IdMatricula}.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio. La matrícula no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<NinoViewModel>> CargarNinosAsync(HttpClient client)
    {
        if (!User.HasPermission(WebPermissions.NinosVer))
            return [];
        using var response = await client.GetAsync("api/Ninos");
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("La API no permitió consultar los niños.");
        return await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
    }

    private async Task CargarOpcionesNinoAsync(MatriculaViewModel model)
    {
        try
        {
            var ninos = await CargarNinosAsync(_httpClientFactory.CreateClient("API"));
            model.Ninos = ninos.OrderBy(n => n.ApellidoNino).ThenBy(n => n.NombreNino)
                .Select(n => new SelectListItem
                {
                    Value = n.IdNino.ToString(),
                    Text = $"{n.ApellidoNino}, {n.NombreNino} · #{n.IdNino}",
                    Selected = n.IdNino == model.IdNino
                }).ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los niños para el formulario de matrícula.");
            ModelState.AddModelError(string.Empty, "No se pudo cargar la lista de niños.");
            model.Ninos = [];
        }
    }

    private async Task CargarResponsablesAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        try
        {
            using var response = await client.GetAsync("api/MatriculaResponsables");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorResponsables = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los responsables asociados.");
                return;
            }
            var vinculos = await response.Content.ReadFromJsonAsync<List<MatriculaResponsableViewModel>>() ?? [];
            detalle.Responsables = vinculos.Where(v => v.IdMatricula == detalle.Matricula.IdMatricula).ToList();
            if (!User.HasPermission(WebPermissions.ResponsablesVer) || detalle.Responsables.Count == 0)
                return;

            using var responsablesResponse = await client.GetAsync("api/Responsables");
            if (!responsablesResponse.IsSuccessStatusCode)
            {
                detalle.ErrorResponsables = await ApiResponseHelper.ErrorMessageAsync(responsablesResponse, "Se muestran los identificadores; no se pudo cargar el directorio de responsables.");
                return;
            }
            var responsables = await responsablesResponse.Content.ReadFromJsonAsync<List<ResponsableViewModel>>() ?? [];
            var porId = responsables.ToDictionary(r => r.IdResponsable);
            foreach (var vinculo in detalle.Responsables)
                if (porId.TryGetValue(vinculo.IdResponsable, out var responsable))
                    vinculo.Responsable = responsable;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los responsables de la matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorResponsables = "No se pudieron cargar los datos asociados.";
        }
    }

    private async Task CargarDocumentosAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        if (!User.HasPermission(WebPermissions.DocumentosVer))
            return;

        try
        {
            using var response = await client.GetAsync("api/Documentos");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorDocumentos = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los documentos asociados.");
                return;
            }

            detalle.Documentos = (await response.Content.ReadFromJsonAsync<List<DocumentoViewModel>>() ?? [])
                .Where(documento => documento.IdMatricula == detalle.Matricula.IdMatricula)
                .OrderBy(documento => documento.IdTipoDocumento)
                .ToList();

            if (!User.HasPermission(WebPermissions.TiposDocumentoVer) || detalle.Documentos.Count == 0)
                return;

            using var tiposResponse = await client.GetAsync("api/TipoDocumentos");
            if (!tiposResponse.IsSuccessStatusCode)
            {
                detalle.ErrorDocumentos = await ApiResponseHelper.ErrorMessageAsync(tiposResponse, "Se muestran los identificadores de tipo; no se pudo cargar el catálogo.");
                return;
            }

            var tipos = await tiposResponse.Content.ReadFromJsonAsync<List<TipoDocumentoViewModel>>() ?? [];
            var nombres = tipos.ToDictionary(tipo => tipo.IdTipoDocumento, tipo => tipo.NombreDocumento);
            foreach (var documento in detalle.Documentos)
                documento.NombreTipoDocumento = nombres.GetValueOrDefault(documento.IdTipoDocumento);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar documentos de matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorDocumentos = "No se pudieron cargar los documentos asociados.";
        }
    }

    private async Task CargarCasasAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        if (!User.HasPermission(WebPermissions.NinosVer)) return;
        try
        {
            using var response = await client.GetAsync("api/Casas");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorCasas = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los datos de vivienda.");
                return;
            }

            detalle.Casas = (await response.Content.ReadFromJsonAsync<List<CasaViewModel>>() ?? [])
                .Where(casa => casa.IdMatricula == detalle.Matricula.IdMatricula)
                .OrderBy(casa => casa.IdCasa)
                .ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los datos de casa de la matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorCasas = "No se pudieron cargar los datos de vivienda asociados.";
        }
    }

    private static object CrearPayload(MatriculaViewModel model) => new
    {
        FechaMatricula = model.FechaMatricula,
        model.IdNino,
        model.AreaCdi,
        model.Nivel,
        model.CuotaMensual,
        model.Observaciones
    };
}
