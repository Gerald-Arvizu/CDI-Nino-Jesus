using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class ResponsablesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ResponsablesController> _logger;

    public ResponsablesController(IHttpClientFactory httpClientFactory, ILogger<ResponsablesController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ResponsablesVer)]
    public async Task<IActionResult> Index(string? buscar, int? idNino)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Responsables");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Buscar = buscar;
                ViewBag.IdNinoOrigen = idNino;
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los responsables.");
                return View(new List<ResponsableViewModel>());
            }

            var responsables = await response.Content.ReadFromJsonAsync<List<ResponsableViewModel>>() ?? [];
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var termino = buscar.Trim();
                responsables = responsables.Where(r =>
                    $"{r.Nombre} {r.Apellido}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    r.Apellido.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (r.Cedula?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Celular?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.TelefonoCasa?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.TelefonoTrabajo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Ocupacion?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }
            await CargarVinculosResumenAsync(client, responsables);
            ViewBag.Buscar = buscar;
            ViewBag.IdNinoOrigen = idNino;
            return View(responsables.OrderBy(r => r.Apellido).ThenBy(r => r.Nombre).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el listado de responsables.");
            ViewBag.Error = "No se pudo conectar con el servicio de responsables.";
            ViewBag.Buscar = buscar;
            ViewBag.IdNinoOrigen = idNino;
            return View(new List<ResponsableViewModel>());
        }
    }

    private async Task CargarVinculosResumenAsync(HttpClient client, List<ResponsableViewModel> responsables)
    {
        var result = new Dictionary<int, List<ResponsableRelacionResumenViewModel>>();
        ViewBag.VinculosResponsables = result;
        if (responsables.Count == 0 || !User.HasPermission(WebPermissions.MatriculasVer)) return;
        try
        {
            using var vinculosResponse = await client.GetAsync("api/MatriculaResponsables");
            using var matriculasResponse = await client.GetAsync("api/Matriculas");
            if (!vinculosResponse.IsSuccessStatusCode || !matriculasResponse.IsSuccessStatusCode) return;
            var ids = responsables.Select(x => x.IdResponsable).ToHashSet();
            var relaciones = await vinculosResponse.Content.ReadFromJsonAsync<List<MatriculaResponsableViewModel>>() ?? [];
            var matriculas = await matriculasResponse.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            var matriculasPorId = matriculas.ToDictionary(x => x.IdMatricula);
            var ninos = new Dictionary<int, string>();
            if (User.HasPermission(WebPermissions.NinosVer))
            {
                using var ninosResponse = await client.GetAsync("api/Ninos");
                if (ninosResponse.IsSuccessStatusCode)
                {
                    var listaNinos = await ninosResponse.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
                    ninos = listaNinos.ToDictionary(x => x.IdNino, x => $"{x.NombreNino} {x.ApellidoNino}".Trim());
                }
            }
            foreach (var relation in relaciones.Where(x => ids.Contains(x.IdResponsable) && matriculasPorId.ContainsKey(x.IdMatricula)))
            {
                var matricula = matriculasPorId[relation.IdMatricula];
                if (!result.TryGetValue(relation.IdResponsable, out var list)) result[relation.IdResponsable] = list = [];
                list.Add(new ResponsableRelacionResumenViewModel { IdNino = matricula.IdNino, IdMatricula = relation.IdMatricula, NombreNino = ninos.GetValueOrDefault(matricula.IdNino, $"Niño #{matricula.IdNino}"), Parentesco = relation.Parentesco, EstadoMatricula = matricula.Estado });
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudieron cargar las matrículas relacionadas en el directorio de responsables.");
        }
        ViewBag.VinculosResponsables = result;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ResponsablesGestionar)]
    public IActionResult Crear(int? idNino = null) => View("Formulario", new ResponsableViewModel { IdNino = idNino });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> Crear(ResponsableViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/Responsables", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                var creado = await response.Content.ReadFromJsonAsync<ResponsableViewModel>();
                if (model.IdNino is int idNino && creado is not null)
                    return RedirectToAction(nameof(Asociar), new { idNino, idResponsable = creado.IdResponsable });

                TempData["ResponsablesExito"] = "El responsable se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el responsable."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar un responsable.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ResponsablesVer)]
    [Authorize(Policy = WebPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Responsables/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["ResponsablesError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el responsable para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<ResponsableViewModel>();
            return model is null ? NotFound() : View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el responsable {IdResponsable}.", id);
            TempData["ResponsablesError"] = "No se pudo conectar con el servicio para cargar el responsable.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> Editar(int id, ResponsableViewModel model)
    {
        model.IdResponsable = id;
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/Responsables/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["ResponsablesExito"] = "Los datos del responsable se actualizaron correctamente.";
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron actualizar los datos del responsable."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el responsable {IdResponsable}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Responsables/{id}");
            if (response.IsSuccessStatusCode)
                TempData["ResponsablesExito"] = "El responsable se eliminó correctamente.";
            else
            {
                TempData["ResponsablesError"] = response.StatusCode == HttpStatusCode.InternalServerError
                    ? "No se pudo eliminar el responsable porque puede estar asociado a una matrícula. Desvincúlelo primero."
                    : await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el responsable.");
                _logger.LogWarning("La API rechazó la eliminación del responsable {IdResponsable}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el responsable {IdResponsable}.", id);
            TempData["ResponsablesError"] = "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.ResponsablesVer)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> Asociar(int idNino, int? idResponsable = null, int? idMatricula = null)
    {
        var model = new ResponsableAsignacionViewModel
        {
            IdNino = idNino,
            IdResponsable = idResponsable ?? 0,
            IdMatricula = idMatricula ?? 0
        };
        await CargarOpcionesAsociacionAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.ResponsablesVer)]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> Asociar(ResponsableAsignacionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarOpcionesAsociacionAsync(model);
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (!await MatriculaPerteneceAlNinoAsync(client, model.IdNino, model.IdMatricula))
            {
                ModelState.AddModelError(nameof(model.IdMatricula), "Seleccione una matrícula perteneciente a este niño.");
                await CargarOpcionesAsociacionAsync(model);
                return View(model);
            }

            using var response = await client.PostAsJsonAsync("api/MatriculaResponsables", new
            {
                model.IdMatricula,
                model.IdResponsable,
                model.Parentesco
            });
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El responsable quedó vinculado a la matrícula del niño.";
                return RedirectToAction("Detalle", "Ninos", new { id = model.IdNino });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo vincular el responsable."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo asociar al responsable {IdResponsable} con la matrícula {IdMatricula}.", model.IdResponsable, model.IdMatricula);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. La relación no se guardó.");
        }

        await CargarOpcionesAsociacionAsync(model);
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> EditarVinculo(int idNino, int idMatricula, int idResponsable)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/MatriculaResponsables/{idMatricula}/{idResponsable}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["NinosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el vínculo del responsable.");
                return RedirectToAction("Detalle", "Ninos", new { id = idNino });
            }

            var vinculo = await response.Content.ReadFromJsonAsync<MatriculaResponsableViewModel>();
            if (vinculo is null)
                return NotFound();
            if (!await MatriculaPerteneceAlNinoAsync(client, idNino, vinculo.IdMatricula))
                return NotFound();
            var model = new ResponsableAsignacionViewModel
            {
                IdNino = idNino,
                IdMatricula = vinculo.IdMatricula,
                IdResponsable = vinculo.IdResponsable,
                Parentesco = vinculo.Parentesco
            };
            return View("EditarVinculo", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el vínculo de matrícula {IdMatricula} y responsable {IdResponsable}.", idMatricula, idResponsable);
            TempData["NinosError"] = "No se pudo conectar con el servicio para cargar el vínculo.";
            return RedirectToAction("Detalle", "Ninos", new { id = idNino });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> EditarVinculo(ResponsableAsignacionViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (!await MatriculaPerteneceAlNinoAsync(client, model.IdNino, model.IdMatricula))
                return NotFound();
            using var response = await client.PutAsJsonAsync($"api/MatriculaResponsables/{model.IdMatricula}/{model.IdResponsable}", new
            {
                model.IdMatricula,
                model.IdResponsable,
                model.Parentesco
            });
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El parentesco del responsable se actualizó.";
                return RedirectToAction("Detalle", "Ninos", new { id = model.IdNino });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el vínculo."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el vínculo del responsable.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. El vínculo no se modificó.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> Desasociar(int idNino, int idMatricula, int idResponsable)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            if (!await MatriculaPerteneceAlNinoAsync(client, idNino, idMatricula))
                return NotFound();
            using var response = await client.DeleteAsync($"api/MatriculaResponsables/{idMatricula}/{idResponsable}");
            if (response.IsSuccessStatusCode)
                TempData["NinosExito"] = "El responsable se quitó de la matrícula; su registro se conservó.";
            else
                TempData["NinosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo quitar al responsable de la matrícula.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo desvincular al responsable {IdResponsable} de la matrícula {IdMatricula}.", idResponsable, idMatricula);
            TempData["NinosError"] = "No se pudo conectar con el servicio. El vínculo no se modificó.";
        }

        return RedirectToAction("Detalle", "Ninos", new { id = idNino });
    }

    private static object CrearPayload(ResponsableViewModel model) => new
    {
        model.Nombre,
        model.Apellido,
        model.Edad,
        model.Cedula,
        model.Ocupacion,
        model.Escolaridad,
        model.DireccionActual,
        model.TelefonoCasa,
        model.Celular,
        model.LugarTrabajo,
        model.TelefonoTrabajo,
        model.HorarioTrabajo,
        model.Salario,
        model.EstadoCivil
    };

    private async Task CargarOpcionesAsociacionAsync(ResponsableAsignacionViewModel model)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var matriculasResponse = await client.GetAsync("api/Matriculas");
            using var responsablesResponse = await client.GetAsync("api/Responsables");
            if (!matriculasResponse.IsSuccessStatusCode || !responsablesResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "No se pudieron cargar las matrículas o los responsables para crear el vínculo.");
                model.Matriculas = [];
                model.Responsables = [];
                return;
            }

            var matriculas = await matriculasResponse.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            var responsables = await responsablesResponse.Content.ReadFromJsonAsync<List<ResponsableViewModel>>() ?? [];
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
            model.Responsables = responsables
                .OrderBy(r => r.Apellido).ThenBy(r => r.Nombre)
                .Select(r => new SelectListItem
                {
                    Value = r.IdResponsable.ToString(),
                    Text = $"{r.Apellido}, {r.Nombre} · #{r.IdResponsable}",
                    Selected = r.IdResponsable == model.IdResponsable
                })
                .ToList();
            if (model.Matriculas.Count == 0)
                ModelState.AddModelError(string.Empty, "Este niño no tiene matrículas para asociar responsables.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar las opciones para vincular responsables al niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio para cargar las opciones.");
            model.Matriculas = [];
            model.Responsables = [];
        }
    }

    private async Task<bool> MatriculaPerteneceAlNinoAsync(HttpClient client, int idNino, int idMatricula)
    {
        using var response = await client.GetAsync("api/Matriculas");
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("No se pudo verificar la matrícula del niño.");
        var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
        return matriculas.Any(m => m.IdNino == idNino && m.IdMatricula == idMatricula);
    }
}
