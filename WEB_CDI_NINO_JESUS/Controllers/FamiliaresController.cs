using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class FamiliaresController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<FamiliaresController> _logger;

    public FamiliaresController(IHttpClientFactory httpClientFactory, ILogger<FamiliaresController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    public async Task<IActionResult> Index(string? buscar, string? parentesco, int? idNino)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Familiars");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Buscar = buscar;
                ViewBag.IdNinoOrigen = idNino;
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los familiares.");
                return View(new List<FamiliarViewModel>());
            }

            var familiares = await response.Content.ReadFromJsonAsync<List<FamiliarViewModel>>() ?? [];
            var familiarIdsPorParentesco = new HashSet<int>();
            var pudoConsultarParentescos = false;
            if (!string.IsNullOrWhiteSpace(buscar) || !string.IsNullOrWhiteSpace(parentesco))
            {
                using var relacionesResponse = await client.GetAsync("api/NinoFamiliars");
                if (relacionesResponse.IsSuccessStatusCode)
                {
                    pudoConsultarParentescos = true;
                    var relaciones = await relacionesResponse.Content.ReadFromJsonAsync<List<NinoFamiliarRelacionViewModel>>() ?? [];
                    familiarIdsPorParentesco = relaciones
                        .Where(r => !string.IsNullOrWhiteSpace(parentesco)
                            ? r.Parentesco.Contains(parentesco.Trim(), StringComparison.OrdinalIgnoreCase)
                            : !string.IsNullOrWhiteSpace(buscar) && r.Parentesco.Contains(buscar.Trim(), StringComparison.OrdinalIgnoreCase))
                        .Select(r => r.IdFamiliar)
                        .ToHashSet();
                }
                else
                {
                    ViewBag.AdvertenciaParentesco = "No se pudo consultar el parentesco; la búsqueda continúa por los datos del familiar.";
                }
            }
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var termino = buscar.Trim();
                familiares = familiares.Where(f =>
                    familiarIdsPorParentesco.Contains(f.IdFamiliar) ||
                    $"{f.Nombre} {f.Apellido}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    f.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    f.Apellido.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (f.Cedula?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (f.Ocupacion?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (f.LugarTrabajo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(parentesco) && pudoConsultarParentescos)
                familiares = familiares.Where(f => familiarIdsPorParentesco.Contains(f.IdFamiliar)).ToList();
            await CargarVinculosResumenAsync(client, familiares);
            ViewBag.Buscar = buscar;
            ViewBag.Parentesco = parentesco;
            ViewBag.IdNinoOrigen = idNino;
            return View(familiares.OrderBy(f => f.Apellido).ThenBy(f => f.Nombre).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el listado de familiares.");
            ViewBag.Error = "No se pudo conectar con el servicio de familiares.";
            ViewBag.Buscar = buscar;
            ViewBag.Parentesco = parentesco;
            ViewBag.IdNinoOrigen = idNino;
            return View(new List<FamiliarViewModel>());
        }
    }

    private async Task CargarVinculosResumenAsync(HttpClient client, List<FamiliarViewModel> familiares)
    {
        var result = new Dictionary<int, List<FamiliarRelacionResumenViewModel>>();
        if (familiares.Count == 0) { ViewBag.VinculosFamiliares = result; return; }
        try
        {
            using var relationsResponse = await client.GetAsync("api/NinoFamiliars");
            if (!relationsResponse.IsSuccessStatusCode) { ViewBag.VinculosFamiliares = result; return; }
            var ids = familiares.Select(f => f.IdFamiliar).ToHashSet();
            var relations = (await relationsResponse.Content.ReadFromJsonAsync<List<NinoFamiliarRelacionViewModel>>() ?? [])
                .Where(r => ids.Contains(r.IdFamiliar)).ToList();
            var ninos = User.HasPermission(WebPermissions.NinosVer)
                ? await ObtenerNinosResumenAsync(client)
                : new Dictionary<int, string>();
            foreach (var relation in relations)
            {
                if (!result.TryGetValue(relation.IdFamiliar, out var list)) result[relation.IdFamiliar] = list = [];
                list.Add(new FamiliarRelacionResumenViewModel { IdNino = relation.IdNino, NombreNino = ninos.GetValueOrDefault(relation.IdNino, $"Niño #{relation.IdNino}"), Parentesco = relation.Parentesco });
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudieron cargar los vínculos infantiles del directorio familiar.");
        }
        ViewBag.VinculosFamiliares = result;
    }

    private static async Task<Dictionary<int, string>> ObtenerNinosResumenAsync(HttpClient client)
    {
        using var response = await client.GetAsync("api/Ninos");
        if (!response.IsSuccessStatusCode) return [];
        var ninos = await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
        return ninos.ToDictionary(n => n.IdNino, n => $"{n.NombreNino} {n.ApellidoNino}".Trim());
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public IActionResult Crear(int? idNino = null) => View("Formulario", new FamiliarViewModel { IdNino = idNino });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Crear(FamiliarViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var payload = new { model.Nombre, model.Apellido, model.Edad, model.Cedula, model.Escolaridad, model.Ocupacion, model.LugarTrabajo };
            using var response = await client.PostAsJsonAsync("api/Familiars", payload);
            if (response.IsSuccessStatusCode)
            {
                var creado = await response.Content.ReadFromJsonAsync<FamiliarViewModel>();
                if (model.IdNino is int idNino && creado is not null)
                    return RedirectToAction(nameof(Asociar), new { idNino, idFamiliar = creado.IdFamiliar });

                TempData["FamiliaresExito"] = "El familiar se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el familiar."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar un familiar.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Familiars/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["FamiliaresError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el familiar para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<FamiliarViewModel>();
            return model is null ? NotFound() : View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el familiar {IdFamiliar}.", id);
            TempData["FamiliaresError"] = "No se pudo conectar con el servicio para cargar el familiar.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Editar(int id, FamiliarViewModel model)
    {
        model.IdFamiliar = id;
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            var payload = new { model.Nombre, model.Apellido, model.Edad, model.Cedula, model.Escolaridad, model.Ocupacion, model.LugarTrabajo };
            using var response = await client.PutAsJsonAsync($"api/Familiars/{id}", payload);
            if (response.IsSuccessStatusCode)
            {
                TempData["FamiliaresExito"] = "Los datos del familiar se actualizaron correctamente.";
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron actualizar los datos del familiar."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el familiar {IdFamiliar}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Familiars/{id}");
            if (response.IsSuccessStatusCode)
                TempData["FamiliaresExito"] = "El familiar se eliminó correctamente.";
            else
            {
                TempData["FamiliaresError"] = response.StatusCode == HttpStatusCode.InternalServerError
                    ? "No se pudo eliminar el familiar porque puede estar vinculado a uno o más niños. Desvincúlelo primero."
                    : await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el familiar.");
                _logger.LogWarning("La API rechazó la eliminación del familiar {IdFamiliar}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el familiar {IdFamiliar}.", id);
            TempData["FamiliaresError"] = "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Asociar(int idNino, int? idFamiliar = null)
    {
        var model = new FamiliarAsignacionViewModel { IdNino = idNino, IdFamiliar = idFamiliar ?? 0 };
        var response = await CargarFamiliaresAsync(model);
        return response is null ? View("Asociar", model) : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Asociar(FamiliarAsignacionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarFamiliaresAsync(model);
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/NinoFamiliars", new
            {
                model.IdNino,
                model.IdFamiliar,
                model.Parentesco
            });
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El familiar quedó vinculado al niño.";
                return RedirectToAction("Detalle", "Ninos", new { id = model.IdNino });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo vincular el familiar."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo vincular el familiar {IdFamiliar} con el niño {IdNino}.", model.IdFamiliar, model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. La relación no se guardó.");
        }

        await CargarFamiliaresAsync(model);
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.FamiliaresVer)]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> EditarParentesco(int idNino, int idFamiliar)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/NinoFamiliars/{idNino}/{idFamiliar}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["NinosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el parentesco.");
                return RedirectToAction("Detalle", "Ninos", new { id = idNino });
            }

            var model = await response.Content.ReadFromJsonAsync<FamiliarAsignacionViewModel>();
            return model is null ? NotFound() : View("EditarParentesco", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el vínculo familiar del niño {IdNino}.", idNino);
            TempData["NinosError"] = "No se pudo conectar con el servicio para cargar el parentesco.";
            return RedirectToAction("Detalle", "Ninos", new { id = idNino });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> EditarParentesco(FamiliarAsignacionViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/NinoFamiliars/{model.IdNino}/{model.IdFamiliar}", new
            {
                model.IdNino,
                model.IdFamiliar,
                model.Parentesco
            });
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El parentesco se actualizó correctamente.";
                return RedirectToAction("Detalle", "Ninos", new { id = model.IdNino });
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el parentesco."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el parentesco del niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. El cambio no se guardó.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> Desasociar(int idNino, int idFamiliar)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/NinoFamiliars/{idNino}/{idFamiliar}");
            if (response.IsSuccessStatusCode)
                TempData["NinosExito"] = "El vínculo se eliminó; el registro del familiar se conservó.";
            else
                TempData["NinosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo quitar el vínculo familiar.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo desvincular el familiar {IdFamiliar} del niño {IdNino}.", idFamiliar, idNino);
            TempData["NinosError"] = "No se pudo conectar con el servicio. El vínculo no se modificó.";
        }

        return RedirectToAction("Detalle", "Ninos", new { id = idNino });
    }

    private async Task<IActionResult?> CargarFamiliaresAsync(FamiliarAsignacionViewModel model)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("API");
            using var response = await client.GetAsync("api/Familiars");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la lista de familiares."));
                model.Familiares = [];
                return null;
            }

            var familiares = await response.Content.ReadFromJsonAsync<List<FamiliarViewModel>>() ?? [];
            model.Familiares = familiares
                .OrderBy(f => f.Apellido).ThenBy(f => f.Nombre)
                .Select(f => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = f.IdFamiliar.ToString(),
                    Text = $"{f.Apellido}, {f.Nombre} · #{f.IdFamiliar}",
                    Selected = f.IdFamiliar == model.IdFamiliar
                })
                .ToList();
            return null;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la lista de familiares para asociar.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio para cargar familiares.");
            model.Familiares = [];
            return null;
        }
    }
}
