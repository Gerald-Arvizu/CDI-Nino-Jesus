using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

[Authorize]
public sealed class RetirosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<RetirosController> _logger;

    public RetirosController(IHttpClientFactory httpClientFactory, ILogger<RetirosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RetirosVer)]
    public async Task<IActionResult> Index(string? buscar, string? autorizada, int? idMatricula)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/PersonaRetiros");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las personas autorizadas para retiro.");
                return View(new List<RetiroPersonalViewModel>());
            }

            var retiros = await response.Content.ReadFromJsonAsync<List<RetiroPersonalViewModel>>() ?? [];
            var matriculas = await CargarMatriculasAsync(client);
            EnriquecerRetiros(retiros, matriculas);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var termino = buscar.Trim();
                retiros = retiros.Where(r =>
                    $"{r.Nombre} {r.Apellido}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.IdPersonaRetiro.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.IdMatricula.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (r.NombreNino?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Parentesco?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Telefono?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.HorarioRetiro?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Observaciones?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            if (autorizada == "si") retiros = retiros.Where(r => r.EsAutorizada).ToList();
            else if (autorizada == "no") retiros = retiros.Where(r => !r.EsAutorizada).ToList();
            if (idMatricula is > 0) retiros = retiros.Where(r => r.IdMatricula == idMatricula.Value).ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Autorizada = autorizada is "si" or "no" ? autorizada : string.Empty;
            ViewBag.IdMatricula = idMatricula;
            ViewBag.AdvertenciaMatriculas = matriculas.Error;
            return View(retiros.OrderBy(r => r.Apellido).ThenBy(r => r.Nombre).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el listado de personas autorizadas para retiro infantil.");
            ViewBag.Error = "No se pudo conectar con el servicio de retiros.";
            ViewBag.Buscar = buscar;
            ViewBag.Autorizada = autorizada is "si" or "no" ? autorizada : string.Empty;
            ViewBag.IdMatricula = idMatricula;
            return View(new List<RetiroPersonalViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RetirosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/PersonaRetiros/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["RetirosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el retiro.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<RetiroPersonalViewModel>();
            if (model is null) return NotFound();
            var matriculas = await CargarMatriculasAsync(client);
            EnriquecerRetiro(model, matriculas);
            ViewBag.AdvertenciaMatriculas = matriculas.Error;
            return View(model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el retiro {IdPersonaRetiro}.", id);
            TempData["RetirosError"] = "No se pudo conectar con el servicio de retiros.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RetirosGestionar)]
    public async Task<IActionResult> Crear(int? idMatricula = null)
    {
        var model = new RetiroPersonalViewModel { IdMatricula = idMatricula ?? 0 };
        await CargarOpcionesMatriculaAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.RetirosGestionar)]
    public async Task<IActionResult> Crear(RetiroPersonalViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarOpcionesMatriculaAsync(model);
            return View("Formulario", model);
        }

        try
        {
            using var response = await _httpClientFactory.CreateClient("API")
                .PostAsJsonAsync("api/PersonaRetiros", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                var creado = await response.Content.ReadFromJsonAsync<RetiroPersonalViewModel>();
                TempData["RetirosExito"] = "La persona autorizada para retiro se registró correctamente.";
                return creado is null
                    ? RedirectToAction(nameof(Index))
                    : RedirectToAction(nameof(Detalle), new { id = creado.IdPersonaRetiro });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la persona autorizada para retiro."));
            _logger.LogWarning("La API rechazó la creación del retiro. HTTP {StatusCode}.", (int)response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar una persona autorizada para retiro.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesMatriculaAsync(model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RetirosVer)]
    [Authorize(Policy = WebPermissions.RetirosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/PersonaRetiros/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["RetirosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el retiro para editarlo.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<RetiroPersonalViewModel>();
            if (model is null) return NotFound();
            await CargarOpcionesMatriculaAsync(model);
            return View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el retiro {IdPersonaRetiro} para editarlo.", id);
            TempData["RetirosError"] = "No se pudo conectar con el servicio de retiros.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.RetirosGestionar)]
    public async Task<IActionResult> Editar(int id, RetiroPersonalViewModel model)
    {
        model.IdPersonaRetiro = id;
        if (!ModelState.IsValid)
        {
            await CargarOpcionesMatriculaAsync(model);
            return View("Formulario", model);
        }

        try
        {
            using var response = await _httpClientFactory.CreateClient("API")
                .PutAsJsonAsync($"api/PersonaRetiros/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["RetirosExito"] = "Los datos de la persona autorizada para retiro se actualizaron correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la persona autorizada para retiro."));
            _logger.LogWarning("La API rechazó la actualización del retiro {IdPersonaRetiro}. HTTP {StatusCode}.", id, (int)response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el retiro {IdPersonaRetiro}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesMatriculaAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.RetirosGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/PersonaRetiros/{id}");
            if (response.IsSuccessStatusCode)
                TempData["RetirosExito"] = "La autorización de retiro se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            else
            {
                TempData["RetirosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la autorización de retiro.");
                _logger.LogWarning("La API rechazó la eliminación del retiro {IdPersonaRetiro}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el retiro {IdPersonaRetiro}.", id);
            TempData["RetirosError"] = "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<(List<MatriculaViewModel> Items, string? Error)> CargarMatriculasAsync(HttpClient client)
    {
        if (!User.HasPermission(WebPermissions.MatriculasVer))
            return ([], "Tu perfil no puede consultar matrículas; se mostrarán sus identificadores.");

        try
        {
            using var response = await client.GetAsync("api/Matriculas");
            if (!response.IsSuccessStatusCode)
                return ([], await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las matrículas."));

            var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            if (User.HasPermission(WebPermissions.NinosVer))
            {
                using var ninosResponse = await client.GetAsync("api/Ninos");
                if (ninosResponse.IsSuccessStatusCode)
                {
                    var ninos = await ninosResponse.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
                    var ninosPorId = ninos.ToDictionary(n => n.IdNino);
                    foreach (var matricula in matriculas)
                    {
                        if (ninosPorId.TryGetValue(matricula.IdNino, out var nino))
                            matricula.NombreNino = $"{nino.NombreNino} {nino.ApellidoNino}";
                    }
                }
            }

            return (matriculas, null);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(exception, "No se pudieron cargar matrículas y niños para enriquecer retiros.");
            return ([], "No se pudo cargar la matrícula relacionada; se mostrarán sus identificadores.");
        }
    }

    private async Task CargarOpcionesMatriculaAsync(RetiroPersonalViewModel model)
    {
        var (matriculas, error) = await CargarMatriculasAsync(_httpClientFactory.CreateClient("API"));
        model.Matriculas = matriculas.OrderByDescending(m => m.FechaMatricula)
            .Select(m => new SelectListItem
            {
                Value = m.IdMatricula.ToString(),
                Text = $"Matrícula #{m.IdMatricula}" +
                    (string.IsNullOrWhiteSpace(m.NombreNino) ? string.Empty : $" · {m.NombreNino}") +
                    (m.FechaMatricula.HasValue ? $" · {m.FechaMatricula:dd/MM/yyyy}" : string.Empty) +
                    (string.IsNullOrWhiteSpace(m.AreaCdi) ? string.Empty : $" · {m.AreaCdi}"),
                Selected = m.IdMatricula == model.IdMatricula
            }).ToList();
        model.AdvertenciaMatriculas = error;
    }

    private static void EnriquecerRetiros(IEnumerable<RetiroPersonalViewModel> retiros, (List<MatriculaViewModel> Items, string? Error) matriculas)
    {
        var porId = matriculas.Items.ToDictionary(m => m.IdMatricula);
        foreach (var retiro in retiros) EnriquecerRetiro(retiro, matriculas, porId);
    }

    private static void EnriquecerRetiro(RetiroPersonalViewModel retiro, (List<MatriculaViewModel> Items, string? Error) matriculas)
    {
        EnriquecerRetiro(retiro, matriculas, matriculas.Items.ToDictionary(m => m.IdMatricula));
    }

    private static void EnriquecerRetiro(RetiroPersonalViewModel retiro, (List<MatriculaViewModel> Items, string? Error) matriculas, Dictionary<int, MatriculaViewModel> porId)
    {
        if (porId.TryGetValue(retiro.IdMatricula, out var matricula))
        {
            retiro.NombreNino = matricula.NombreNino;
            retiro.FechaMatricula = matricula.FechaMatricula;
            retiro.AreaCdi = matricula.AreaCdi;
            retiro.Nivel = matricula.Nivel;
        }
    }

    private static object CrearPayload(RetiroPersonalViewModel model) => new
    {
        model.IdMatricula,
        model.Nombre,
        model.Apellido,
        model.Parentesco,
        model.Telefono,
        model.HorarioRetiro,
        model.EsAutorizada,
        model.Observaciones
    };
}
