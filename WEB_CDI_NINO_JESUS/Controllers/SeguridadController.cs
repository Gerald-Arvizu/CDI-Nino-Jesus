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
public sealed class SeguridadController : Controller
{
    private readonly IHttpClientFactory _clients;
    private readonly ILogger<SeguridadController> _logger;

    public SeguridadController(IHttpClientFactory clients, ILogger<SeguridadController> logger)
    {
        _clients = clients;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RolesVer)]
    [Authorize(Policy = WebPermissions.PermisosVer)]
    public async Task<IActionResult> Index()
    {
        try
        {
            using var response = await _clients.CreateClient("API").GetAsync("api/SeguridadUsuarios");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar el listado de usuarios.");
                return View(new List<SeguridadUsuarioResumenViewModel>());
            }
            return View(await response.Content.ReadFromJsonAsync<List<SeguridadUsuarioResumenViewModel>>() ?? []);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo cargar el módulo de administración de seguridad.");
            ViewBag.Error = "No se pudo conectar con la API de seguridad.";
            return View(new List<SeguridadUsuarioResumenViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.RolesVer)]
    [Authorize(Policy = WebPermissions.PermisosVer)]
    public async Task<IActionResult> Usuario(int id)
    {
        try
        {
            var client = _clients.CreateClient("API");
            using var userResponse = await client.GetAsync($"api/SeguridadUsuarios/{id}");
            if (userResponse.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!userResponse.IsSuccessStatusCode)
            {
                TempData["SeguridadError"] = await ApiResponseHelper.ErrorMessageAsync(userResponse, "No se pudo consultar la seguridad del usuario.");
                return RedirectToAction(nameof(Index));
            }
            var detail = await userResponse.Content.ReadFromJsonAsync<SeguridadUsuarioDetalleResponse>();
            if (detail is null) return NotFound();

            using var rolesResponse = await client.GetAsync("api/SeguridadUsuarios/roles");
            if (!rolesResponse.IsSuccessStatusCode)
            {
                TempData["SeguridadError"] = await ApiResponseHelper.ErrorMessageAsync(rolesResponse, "No se pudo cargar el catálogo de roles.");
                return RedirectToAction(nameof(Index));
            }
            var roles = await rolesResponse.Content.ReadFromJsonAsync<List<SeguridadRolViewModel>>() ?? [];
            var model = CreateEditModel(detail, roles);
            ViewBag.EsUsuarioActual = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value == id.ToString();
            return View(model);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "No se pudo consultar la configuración de seguridad del usuario {IdUsuario}.", id);
            TempData["SeguridadError"] = "No se pudo conectar con la API de seguridad.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.RolesGestionar)]
    [Authorize(Policy = WebPermissions.PermisosGestionar)]
    public async Task<IActionResult> Usuario(int id, SeguridadUsuarioEditarViewModel model)
    {
        model.IdUsuario = id;
        if (!ModelState.IsValid)
        {
            await ReloadFormOptionsAsync(model);
            return View(model);
        }
        try
        {
            using var response = await _clients.CreateClient("API").PutAsJsonAsync(
                $"api/SeguridadUsuarios/{id}",
                new { idRol = model.IdRol, permisosHabilitados = model.PermisosHabilitados.Distinct().ToList() });
            if (response.IsSuccessStatusCode)
            {
                TempData["SeguridadExito"] = "El rol y los permisos se guardaron correctamente.";
                return RedirectToAction(nameof(Usuario), new { id });
            }
            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            ModelState.AddModelError(string.Empty,
                await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo guardar la configuración de seguridad."));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "No se pudo guardar la seguridad del usuario {IdUsuario}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con la API. La configuración no se modificó.");
        }
        await ReloadFormOptionsAsync(model);
        return View(model);
    }

    private async Task ReloadFormOptionsAsync(SeguridadUsuarioEditarViewModel model)
    {
        try
        {
            using var response = await _clients.CreateClient("API").GetAsync($"api/SeguridadUsuarios/{model.IdUsuario}");
            if (!response.IsSuccessStatusCode) return;
            var detail = await response.Content.ReadFromJsonAsync<SeguridadUsuarioDetalleResponse>();
            if (detail is not null)
            {
                model.NombreCompleto = $"{detail.Usuario.Nombre} {detail.Usuario.Apellido}";
                model.Usuario = detail.Usuario.Usuario;
                model.NombreRolActual = detail.Usuario.NombreRol;
                model.Activo = detail.Usuario.Activo;
                model.Permisos = detail.Permisos;
            }
            using var rolesResponse = await _clients.CreateClient("API").GetAsync("api/SeguridadUsuarios/roles");
            if (rolesResponse.IsSuccessStatusCode)
                model.Roles = await rolesResponse.Content.ReadFromJsonAsync<List<SeguridadRolViewModel>>() ?? [];
            model.PermisosPorModulo = GroupPermissions(model.Permisos);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudieron recargar opciones de seguridad para el formulario {IdUsuario}.", model.IdUsuario);
        }
    }

    private static SeguridadUsuarioEditarViewModel CreateEditModel(SeguridadUsuarioDetalleResponse detail, List<SeguridadRolViewModel> roles)
    {
        var model = new SeguridadUsuarioEditarViewModel
        {
            IdUsuario = detail.Usuario.IdUsuario,
            NombreCompleto = $"{detail.Usuario.Nombre} {detail.Usuario.Apellido}",
            Usuario = detail.Usuario.Usuario,
            NombreRolActual = detail.Usuario.NombreRol,
            Activo = detail.Usuario.Activo,
            IdRol = detail.Usuario.IdRol,
            Permisos = detail.Permisos,
            Roles = roles,
            PermisosHabilitados = detail.Permisos.Where(p => p.Permitido).Select(p => p.IdPermiso).ToList()
        };
        model.PermisosPorModulo = GroupPermissions(model.Permisos);
        return model;
    }

    private static Dictionary<string, List<SeguridadPermisoViewModel>> GroupPermissions(List<SeguridadPermisoViewModel> permissions) =>
        permissions.GroupBy(p => GetModule(p.NombrePermiso))
            .OrderBy(g => ModuleOrder.IndexOf(g.Key))
            .ToDictionary(g => g.Key, g => g.OrderBy(p => p.NombrePermiso).ToList());

    private static readonly List<string> ModuleOrder = [
        "Gestión infantil", "Matrículas", "Familiares", "Responsables", "Salud", "Vacunas", "Hábitos",
        "Documentos", "Personas autorizadas", "Personal", "Inventario", "Seguridad del sistema", "Otros permisos"];

    private static string GetModule(string permission) => permission switch
    {
        var p when p.StartsWith("ninos.", StringComparison.Ordinal) || p.StartsWith("contactos_emergencia.", StringComparison.Ordinal) => "Gestión infantil",
        var p when p.StartsWith("matriculas.", StringComparison.Ordinal) => "Matrículas",
        var p when p.StartsWith("familiares.", StringComparison.Ordinal) => "Familiares",
        var p when p.StartsWith("responsables.", StringComparison.Ordinal) => "Responsables",
        var p when p.StartsWith("salud.", StringComparison.Ordinal) => "Salud",
        var p when p.StartsWith("vacunas.", StringComparison.Ordinal) => "Vacunas",
        var p when p.StartsWith("habitos.", StringComparison.Ordinal) => "Hábitos",
        var p when p.StartsWith("documentos.", StringComparison.Ordinal) || p.StartsWith("tipos_documento.", StringComparison.Ordinal) => "Documentos",
        var p when p.StartsWith("retiros.", StringComparison.Ordinal) => "Personas autorizadas",
        var p when p.StartsWith("empleados.", StringComparison.Ordinal) || p.StartsWith("contratos.", StringComparison.Ordinal) || p.StartsWith("solicitudes_empleo.", StringComparison.Ordinal) => "Personal",
        var p when p.StartsWith("productos.", StringComparison.Ordinal) || p.StartsWith("categorias.", StringComparison.Ordinal) || p.StartsWith("movimientos_inventario.", StringComparison.Ordinal) => "Inventario",
        var p when p.StartsWith("roles.", StringComparison.Ordinal) || p.StartsWith("permisos.", StringComparison.Ordinal) || p.StartsWith("usuarios.", StringComparison.Ordinal) => "Seguridad del sistema",
        _ => "Otros permisos"
    };

    private sealed class SeguridadUsuarioDetalleResponse
    {
        public SeguridadUsuarioResumenViewModel Usuario { get; set; } = new();
        public List<SeguridadPermisoViewModel> Permisos { get; set; } = [];
    }
}
