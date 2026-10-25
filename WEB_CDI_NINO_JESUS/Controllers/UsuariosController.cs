using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class UsuariosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(IHttpClientFactory httpClientFactory, ILogger<UsuariosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.UsuariosVer)]
    public async Task<IActionResult> Index(string? buscar, string? estado)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Usuarios");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los usuarios.");
                return View(new List<UsuarioViewModel>());
            }

            var usuarios = await response.Content.ReadFromJsonAsync<List<UsuarioViewModel>>() ?? [];
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var term = buscar.Trim();
                usuarios = usuarios.Where(usuario =>
                    usuario.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    usuario.Apellido.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    usuario.Usuario1.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (usuario.Correo?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    usuario.IdRol.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (estado == "activo") usuarios = usuarios.Where(usuario => usuario.Activo).ToList();
            else if (estado == "inactivo") usuarios = usuarios.Where(usuario => !usuario.Activo).ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View(usuarios.OrderBy(usuario => usuario.Apellido).ThenBy(usuario => usuario.Nombre).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el listado de usuarios.");
            ViewBag.Error = "No se pudo conectar con el servicio de usuarios.";
            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View(new List<UsuarioViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.UsuariosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Usuarios/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["UsuariosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar el usuario.");
                return RedirectToAction(nameof(Index));
            }

            var usuario = await response.Content.ReadFromJsonAsync<UsuarioViewModel>();
            return usuario is null ? NotFound() : View(usuario);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar el usuario {IdUsuario}.", id);
            TempData["UsuariosError"] = "No se pudo conectar con el servicio de usuarios.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.UsuariosCrear)]
    public IActionResult Crear() => View("Formulario", new UsuarioFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.UsuariosCrear)]
    public async Task<IActionResult> Crear(UsuarioFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Formulario", model);
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").PostAsJsonAsync("api/Usuarios", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["UsuariosExito"] = "El usuario se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar el usuario."));
            _logger.LogWarning("La API rechazó la creación de un usuario. HTTP {StatusCode}.", (int)response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo crear el usuario.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.UsuariosEditar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Usuarios/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["UsuariosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el usuario para editarlo.");
                return RedirectToAction(nameof(Index));
            }

            var usuario = await response.Content.ReadFromJsonAsync<UsuarioViewModel>();
            if (usuario is null) return NotFound();
            return View("Formulario", new UsuarioFormViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Usuario1 = usuario.Usuario1,
                Correo = usuario.Correo,
                Activo = usuario.Activo,
                IdRol = usuario.IdRol
            });
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el usuario {IdUsuario} para edición.", id);
            TempData["UsuariosError"] = "No se pudo conectar con el servicio de usuarios.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.UsuariosEditar)]
    public async Task<IActionResult> Editar(int id, UsuarioFormViewModel model)
    {
        model.IdUsuario = id;
        if (!ModelState.IsValid) return View("Formulario", model);
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").PutAsJsonAsync($"api/Usuarios/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["UsuariosExito"] = "El usuario se actualizó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar el usuario."));
            _logger.LogWarning("La API rechazó la edición del usuario {IdUsuario}. HTTP {StatusCode}.", id, (int)response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el usuario {IdUsuario}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.UsuariosEliminar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").DeleteAsync($"api/Usuarios/{id}");
            if (response.IsSuccessStatusCode)
                TempData["UsuariosExito"] = "El usuario se eliminó correctamente.";
            else
            {
                TempData["UsuariosError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar el usuario.");
                _logger.LogWarning("La API rechazó la eliminación del usuario {IdUsuario}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el usuario {IdUsuario}.", id);
            TempData["UsuariosError"] = "No se pudo conectar con el servicio. El usuario no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private static object CrearPayload(UsuarioFormViewModel model) => new
    {
        model.Nombre,
        model.Apellido,
        model.Usuario1,
        model.Contrasena,
        model.Correo,
        model.Activo,
        model.IdRol
    };
}
