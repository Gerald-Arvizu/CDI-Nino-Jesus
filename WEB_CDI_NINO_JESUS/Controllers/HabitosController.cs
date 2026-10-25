using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class HabitosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HabitosController> _logger;

    public HabitosController(IHttpClientFactory httpClientFactory, ILogger<HabitosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.HabitosVer)]
    public async Task<IActionResult> Index(string? busqueda)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Habitos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el listado de hábitos.");
                return View(new List<HabitoViewModel>());
            }

            var habitos = await response.Content.ReadFromJsonAsync<List<HabitoViewModel>>() ?? [];
            var ninos = await ObtenerNinosAsync(client);
            var ninosPorId = ninos.Items?.ToDictionary(n => n.IdNino) ?? [];
            foreach (var habito in habitos)
                habito.NombreNino = ninosPorId.TryGetValue(habito.IdNino, out var nino)
                    ? $"{nino.NombreNino} {nino.ApellidoNino}"
                    : $"Niño #{habito.IdNino}";

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                habitos = habitos.Where(h =>
                    (h.NombreNino?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    h.IdNino.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (h.Apetito?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (h.Sueno?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (h.Comportamiento?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (h.TipoJuego?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            ViewBag.Busqueda = busqueda;
            ViewBag.Advertencia = ninos.Error;
            return View(habitos.OrderBy(h => h.NombreNino).ThenBy(h => h.IdHabito).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el listado de hábitos desde la API.");
            ViewBag.Error = "No se pudo conectar con el servicio de hábitos. Inténtelo nuevamente.";
            return View(new List<HabitoViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.HabitosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Habitos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["HabitosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el hábito.");
                return RedirectToAction(nameof(Index));
            }

            var habito = await response.Content.ReadFromJsonAsync<HabitoViewModel>();
            if (habito is null)
                return NotFound();

            await CargarNombreNinoAsync(client, habito);
            return View(habito);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el hábito {IdHabito}.", id);
            TempData["HabitosError"] = "No se pudo conectar con el servicio de hábitos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.HabitosGestionar)]
    public async Task<IActionResult> Crear(int? idNino = null)
    {
        var model = new HabitoViewModel { IdNino = idNino.GetValueOrDefault() };
        var client = _httpClientFactory.CreateClient("API");
        await CargarListaNinosAsync(client, model);

        if (idNino.HasValue && idNino.Value > 0)
        {
            var existente = await BuscarPorNinoAsync(client, idNino.Value);
            if (existente.Error is not null)
            {
                TempData["HabitosError"] = existente.Error;
                return RedirectToAction("Detalle", "Ninos", new { id = idNino.Value });
            }
            if (existente.Habito is not null)
            {
                TempData["HabitosError"] = "Este niño ya tiene un registro de hábitos. Puede consultarlo o editarlo desde su ficha.";
                return RedirectToAction(nameof(Detalle), new { id = existente.Habito.IdHabito });
            }
        }

        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.HabitosGestionar)]
    public async Task<IActionResult> Crear(HabitoViewModel model)
    {
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            var existente = await BuscarPorNinoAsync(client, model.IdNino);
            if (existente.Error is not null)
                ModelState.AddModelError(string.Empty, existente.Error);
            else if (existente.Habito is not null)
                ModelState.AddModelError(nameof(model.IdNino), "Este niño ya tiene un registro de hábitos.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PostAsJsonAsync("api/Habitos", CrearPayload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["HabitosExito"] = "El registro de hábitos se guardó correctamente.";
                    var created = await response.Content.ReadFromJsonAsync<HabitoViewModel>();
                    return created is null
                        ? RedirectToAction(nameof(Index))
                        : RedirectToAction(nameof(Detalle), new { id = created.IdHabito });
                }

                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el hábito."));
                _logger.LogWarning("La API rechazó la creación de un hábito. HTTP {StatusCode}.", (int)response.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(exception, "No se pudo registrar un hábito para el niño {IdNino}.", model.IdNino);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }

        await CargarListaNinosAsync(client, model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.HabitosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Habitos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["HabitosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el hábito para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<HabitoViewModel>();
            if (model is null)
                return NotFound();
            await CargarListaNinosAsync(client, model);
            return View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el hábito {IdHabito} para editar.", id);
            TempData["HabitosError"] = "No se pudo conectar con el servicio de hábitos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.HabitosGestionar)]
    public async Task<IActionResult> Editar(int id, HabitoViewModel model)
    {
        model.IdHabito = id;
        var client = _httpClientFactory.CreateClient("API");
        if (ModelState.IsValid)
        {
            var existente = await BuscarPorNinoAsync(client, model.IdNino);
            if (existente.Error is not null)
                ModelState.AddModelError(string.Empty, existente.Error);
            else if (existente.Habito is not null && existente.Habito.IdHabito != id)
                ModelState.AddModelError(nameof(model.IdNino), "El niño seleccionado ya tiene otro registro de hábitos.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                using var response = await client.PutAsJsonAsync($"api/Habitos/{id}", CrearPayload(model));
                if (response.IsSuccessStatusCode)
                {
                    TempData["HabitosExito"] = "El registro de hábitos se actualizó correctamente.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el hábito."));
                _logger.LogWarning("La API rechazó la actualización del hábito {IdHabito}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(exception, "No se pudo actualizar el hábito {IdHabito}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }
        }

        await CargarListaNinosAsync(client, model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.HabitosGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Habitos/{id}");
            if (response.IsSuccessStatusCode)
                TempData["HabitosExito"] = "El registro de hábitos se eliminó correctamente.";
            else if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            else
            {
                TempData["HabitosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el registro de hábitos.");
                _logger.LogWarning("La API rechazó la eliminación del hábito {IdHabito}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el hábito {IdHabito}.", id);
            TempData["HabitosError"] = "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<(List<NinoViewModel>? Items, string? Error)> ObtenerNinosAsync(HttpClient client)
    {
        using var response = await client.GetAsync("api/Ninos");
        if (!response.IsSuccessStatusCode)
            return (null, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los niños."));
        return (await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [], null);
    }

    private async Task CargarListaNinosAsync(HttpClient client, HabitoViewModel model)
    {
        try
        {
            var result = await ObtenerNinosAsync(client);
            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                model.Ninos = [];
                return;
            }

            model.Ninos = result.Items!
                .OrderBy(n => n.ApellidoNino).ThenBy(n => n.NombreNino)
                .Select(n => new SelectListItem
                {
                    Value = n.IdNino.ToString(),
                    Text = $"{n.NombreNino} {n.ApellidoNino} · #{n.IdNino}",
                    Selected = n.IdNino == model.IdNino
                }).ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la lista de niños para el formulario de hábitos.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio de niños.");
            model.Ninos = [];
        }
    }

    private async Task CargarNombreNinoAsync(HttpClient client, HabitoViewModel model)
    {
        try
        {
            using var response = await client.GetAsync($"api/Ninos/{model.IdNino}");
            if (response.IsSuccessStatusCode)
            {
                var nino = await response.Content.ReadFromJsonAsync<NinoViewModel>();
                model.NombreNino = nino is null ? null : $"{nino.NombreNino} {nino.ApellidoNino}";
            }
            else
                ViewBag.Advertencia = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el nombre del niño.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(exception, "No se pudo cargar el nombre del niño {IdNino}.", model.IdNino);
            ViewBag.Advertencia = "No se pudo cargar el nombre del niño relacionado.";
        }
    }

    private async Task<(HabitoViewModel? Habito, string? Error)> BuscarPorNinoAsync(HttpClient client, int idNino)
    {
        try
        {
            using var response = await client.GetAsync("api/Habitos");
            if (!response.IsSuccessStatusCode)
                return (null, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo verificar el registro de hábitos existente."));
            var habitos = await response.Content.ReadFromJsonAsync<List<HabitoViewModel>>() ?? [];
            return (habitos.FirstOrDefault(h => h.IdNino == idNino), null);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo verificar si el niño {IdNino} ya tiene un hábito.", idNino);
            return (null, "No se pudo verificar el registro existente. Inténtelo nuevamente.");
        }
    }

    private static object CrearPayload(HabitoViewModel model) => new
    {
        model.IdNino,
        model.Apetito,
        model.Sueno,
        model.PreferenciaMusica,
        model.SuccionDedo,
        model.UsoChupete,
        model.UsaColchon,
        model.UsaAlmohada,
        model.PresentaBerrinches,
        model.Comportamiento,
        model.TipoJuego,
        model.ControlEsfinteres,
        model.Miedos,
        model.Observaciones
    };
}
