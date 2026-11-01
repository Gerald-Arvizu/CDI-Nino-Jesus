using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

[Authorize(Policy = WebPermissions.MatriculasVer)]
public sealed class AsignacionDocenteController : Controller
{
    private readonly IHttpClientFactory _clients;
    private readonly ILogger<AsignacionDocenteController> _logger;

    public AsignacionDocenteController(IHttpClientFactory clients, ILogger<AsignacionDocenteController> logger)
    {
        _clients = clients;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = await CargarIndiceAsync(ct);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> CrearNivel(NivelEducativoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) { TempData["AsignacionError"] = "Revise el nombre y código del nivel."; return RedirectToAction(nameof(Index)); }
        await EnviarAsync(HttpMethod.Post, "niveles", new { model.Nombre, model.Codigo, model.Descripcion, model.Activo }, "Nivel educativo creado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> CrearAnio(AnioEscolarFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid || !model.FechaInicio.HasValue || !model.FechaFin.HasValue || model.FechaInicio >= model.FechaFin)
        { TempData["AsignacionError"] = "Revise el código y el rango de fechas del año escolar."; return RedirectToAction(nameof(Index)); }
        await EnviarAsync(HttpMethod.Post, "anios-escolares", new { model.Codigo, FechaInicio = model.FechaInicio.Value, FechaFin = model.FechaFin.Value, model.Estado }, "Año escolar creado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> CrearGrupo(GrupoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) { TempData["AsignacionError"] = "Complete nivel, año escolar, nombre y código del grupo."; return RedirectToAction(nameof(Index)); }
        await EnviarAsync(HttpMethod.Post, "grupos", new { model.IdNivel, model.IdAnioEscolar, model.Nombre, model.Codigo, model.Descripcion, model.Estado }, "Grupo creado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditarNivel(int id, CancellationToken ct)
    {
        var model = await ObtenerListaAsync<NivelEducativoFormViewModel>("niveles", ct);
        var selected = model.FirstOrDefault(x => x.IdNivel == id);
        return selected is null ? NotFound() : View("Nivel", selected);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> EditarNivel(int id, NivelEducativoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View("Nivel", model);
        await EnviarAsync(HttpMethod.Put, $"niveles/{id}", model, "Nivel actualizado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditarAnio(int id, CancellationToken ct)
    {
        var items = await ObtenerListaAsync<AnioEscolarFormViewModel>("anios-escolares", ct);
        var selected = items.FirstOrDefault(x => x.IdAnioEscolar == id);
        return selected is null ? NotFound() : View("Anio", selected);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> EditarAnio(int id, AnioEscolarFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid || !model.FechaInicio.HasValue || !model.FechaFin.HasValue || model.FechaInicio >= model.FechaFin)
        { ModelState.AddModelError(string.Empty, "El rango de fechas no es válido."); return View("Anio", model); }
        await EnviarAsync(HttpMethod.Put, $"anios-escolares/{id}", new { model.IdAnioEscolar, model.Codigo, FechaInicio = model.FechaInicio.Value, FechaFin = model.FechaFin.Value, model.Estado }, "Año escolar actualizado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditarGrupo(int id, CancellationToken ct)
    {
        var items = await ObtenerListaAsync<GrupoFormViewModel>("grupos", ct);
        var selected = items.FirstOrDefault(x => x.IdGrupo == id);
        if (selected is null) return NotFound();
        await PrepararCatalogosGrupoAsync(ct);
        return View("Grupo", selected);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> EditarGrupo(int id, GrupoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) { await PrepararCatalogosGrupoAsync(ct); return View("Grupo", model); }
        await EnviarAsync(HttpMethod.Put, $"grupos/{id}", model, "Grupo actualizado.", ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var model = await ObtenerObjetoAsync<AsignacionGrupoDetalleViewModel>($"grupos/{id}/detalle", ct);
        if (model is null) return NotFound();
        model.DocentesDisponibles = await ObtenerListaAsync<DocenteElegibleViewModel>("docentes-elegibles", ct);
        model.MatriculasDisponibles = await ObtenerListaAsync<MatriculaAsignableViewModel>("matriculas-elegibles", ct);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> HistorialMatricula(int id, CancellationToken ct)
    {
        try
        {
            var client = _clients.CreateClient("API");
            using var enrollmentResponse = await client.GetAsync($"api/Matriculas/{id}", ct);
            if (enrollmentResponse.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!enrollmentResponse.IsSuccessStatusCode) return Forbid();
            var enrollment = await enrollmentResponse.Content.ReadFromJsonAsync<MatriculaViewModel>(cancellationToken: ct);
            if (enrollment is null) return NotFound();

            var model = new HistorialAsignacionMatriculaViewModel { IdMatricula = id, IdNino = enrollment.IdNino };
            using var historyResponse = await client.GetAsync($"api/AsignacionDocente/matriculas/{id}/historial-grupos", ct);
            if (!historyResponse.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(historyResponse, "No se pudo cargar el historial de grupos.");
                return View(model);
            }
            model.Historial = await historyResponse.Content.ReadFromJsonAsync<List<MatriculaGrupoHistorialViewModel>>(cancellationToken: ct) ?? [];

            if (User.HasPermission(WebPermissions.NinosVer))
            {
                using var childResponse = await client.GetAsync($"api/Ninos/{enrollment.IdNino}", ct);
                if (childResponse.IsSuccessStatusCode)
                {
                    var child = await childResponse.Content.ReadFromJsonAsync<NinoViewModel>(cancellationToken: ct);
                    if (child is not null) model.NombreNino = $"{child.NombreNino} {child.ApellidoNino}";
                }
            }
            return View(model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el historial para la matrícula {IdMatricula}.", id);
            ViewBag.Error = "No se pudo conectar con los servicios del expediente.";
            return View(new HistorialAsignacionMatriculaViewModel { IdMatricula = id });
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> AsignarDocente(int id, AsignarDocenteFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid || !model.FechaInicio.HasValue) { TempData["AsignacionError"] = "Seleccione el docente y la fecha de inicio."; return RedirectToAction(nameof(Detalle), new { id }); }
        await EnviarAsync(HttpMethod.Post, $"grupos/{id}/docente", new { model.IdEmpleado, FechaInicio = model.FechaInicio.Value, model.Observaciones }, "La responsabilidad docente se actualizó conservando el historial.", ct);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> AsignarMatricula(AsignarMatriculaGrupoFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid || !model.FechaInicio.HasValue) { TempData["AsignacionError"] = "Seleccione la matrícula, grupo y fecha de inicio."; return RedirectToAction(nameof(Detalle), new { id = model.IdGrupo }); }
        await EnviarAsync(HttpMethod.Post, $"matriculas/{model.IdMatricula}/grupo", new { model.IdMatricula, model.IdGrupo, FechaInicio = model.FechaInicio.Value, model.Observaciones }, "La matrícula se asignó al grupo conservando los cambios anteriores.", ct);
        return RedirectToAction(nameof(Detalle), new { id = model.IdGrupo });
    }

    private async Task<AsignacionDocenteIndexViewModel> CargarIndiceAsync(CancellationToken ct)
    {
        var model = new AsignacionDocenteIndexViewModel();
        try
        {
            model.Niveles = await ObtenerListaAsync<NivelEducativoFormViewModel>("niveles", ct);
            model.Anios = await ObtenerListaAsync<AnioEscolarFormViewModel>("anios-escolares", ct);
            model.Grupos = await ObtenerListaAsync<GrupoFormViewModel>("grupos", ct);
            model.Docentes = await ObtenerListaAsync<DocenteElegibleViewModel>("docentes-elegibles", ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el módulo de asignación docente.");
            ViewBag.Error = "No se pudo conectar con los servicios de asignación docente.";
        }
        return model;
    }

    private async Task PrepararCatalogosGrupoAsync(CancellationToken ct)
    {
        ViewBag.Niveles = await ObtenerListaAsync<NivelEducativoFormViewModel>("niveles", ct);
        ViewBag.Anios = (await ObtenerListaAsync<AnioEscolarFormViewModel>("anios-escolares", ct)).Where(x => x.Estado != "CERRADO").ToList();
    }

    private async Task<List<T>> ObtenerListaAsync<T>(string path, CancellationToken ct)
    {
        using var response = await _clients.CreateClient("API").GetAsync($"api/AsignacionDocente/{path}", ct);
        if (!response.IsSuccessStatusCode) return [];
        return await response.Content.ReadFromJsonAsync<List<T>>(cancellationToken: ct) ?? [];
    }

    private async Task<T?> ObtenerObjetoAsync<T>(string path, CancellationToken ct) where T : class
    {
        using var response = await _clients.CreateClient("API").GetAsync($"api/AsignacionDocente/{path}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
    }

    private async Task EnviarAsync(HttpMethod method, string path, object payload, string success, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(method, $"api/AsignacionDocente/{path}") { Content = JsonContent.Create(payload) };
            using var response = await _clients.CreateClient("API").SendAsync(request, ct);
            if (response.IsSuccessStatusCode) TempData["AsignacionExito"] = success;
            else TempData["AsignacionError"] = await ApiResponseHelper.ErrorMessageAsync(response, "La API rechazó la operación. Revise los datos y permisos.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "Error al guardar en el módulo de asignación docente.");
            TempData["AsignacionError"] = "No se pudo conectar con la API para guardar los cambios.";
        }
    }
}
