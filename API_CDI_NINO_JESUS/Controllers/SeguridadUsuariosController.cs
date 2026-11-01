using System.Security.Claims;
using System.Data;
using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/SeguridadUsuarios")]
[Authorize]
public sealed class SeguridadUsuariosController : ControllerBase
{
    private const string PermisosGestionar = ApiPermissions.PermisosGestionar;
    private const string RolesGestionar = ApiPermissions.RolesGestionar;
    private readonly CdiNinoJesusContext _context;

    public SeguridadUsuariosController(CdiNinoJesusContext context) => _context = context;

    [HttpGet]
    [Authorize(Policy = ApiPermissions.RolesVer)]
    [Authorize(Policy = ApiPermissions.PermisosVer)]
    public async Task<ActionResult<IReadOnlyList<SeguridadUsuarioResumenDto>>> GetUsuarios()
    {
        var users = await _context.Usuarios.AsNoTracking()
            .Include(u => u.IdRolNavigation)
            .OrderBy(u => u.Apellido).ThenBy(u => u.Nombre)
            .Select(u => new SeguridadUsuarioResumenDto(
                u.IdUsuario, u.Nombre, u.Apellido, u.Usuario1, u.Correo, u.Activo,
                u.IdRol, u.IdRolNavigation.NombreRol))
            .ToListAsync();
        return Ok(users);
    }

    [HttpGet("roles")]
    [Authorize(Policy = ApiPermissions.RolesVer)]
    public async Task<ActionResult> GetRoles() => Ok(await _context.Roles.AsNoTracking()
        .Include(r => r.IdPermisos)
        .OrderBy(r => r.NombreRol)
        .Select(r => new { r.IdRol, r.NombreRol, r.Descripcion, IdPermisos = r.IdPermisos.Select(p => p.IdPermiso).ToList() })
        .ToListAsync());

    [HttpGet("{id:int}")]
    [Authorize(Policy = ApiPermissions.RolesVer)]
    [Authorize(Policy = ApiPermissions.PermisosVer)]
    public async Task<ActionResult<SeguridadUsuarioDetalleDto>> GetUsuario(int id)
    {
        var user = await _context.Usuarios.AsNoTracking()
            .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);
        if (user is null) return NotFound(new { mensaje = "Usuario no encontrado." });

        var overrides = user.UsuarioPermisos.ToDictionary(p => p.IdPermiso, p => p.Permitido);
        var inheritedIds = user.IdRolNavigation.IdPermisos.Select(p => p.IdPermiso).ToHashSet();
        var permissions = await _context.Permisos.AsNoTracking()
            .OrderBy(p => p.NombrePermiso)
            .Select(p => new
            {
                p.IdPermiso,
                p.NombrePermiso,
                p.Descripcion
            })
            .ToListAsync();
        var dtoPermissions = permissions.Select(p =>
        {
            bool? direct = overrides.TryGetValue(p.IdPermiso, out var allowed) ? allowed : null;
            return new SeguridadPermisoDto(p.IdPermiso, p.NombrePermiso, p.Descripcion,
                inheritedIds.Contains(p.IdPermiso), direct, direct ?? inheritedIds.Contains(p.IdPermiso));
        }).ToList();

        return Ok(new SeguridadUsuarioDetalleDto(
            new SeguridadUsuarioResumenDto(user.IdUsuario, user.Nombre, user.Apellido,
                user.Usuario1, user.Correo, user.Activo, user.IdRol, user.IdRolNavigation.NombreRol),
            dtoPermissions));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = RolesGestionar)]
    [Authorize(Policy = PermisosGestionar)]
    public async Task<IActionResult> Actualizar(int id, ActualizarSeguridadUsuarioDto dto)
    {
        if (dto.IdRol <= 0 || dto.PermisosHabilitados.Any(idPermiso => idPermiso <= 0) ||
            dto.PermisosHabilitados.Count != dto.PermisosHabilitados.Distinct().Count())
            return BadRequest(new { mensaje = "El rol o la lista de permisos no es válida." });

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var user = await _context.Usuarios
            .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);
        if (user is null) return NotFound(new { mensaje = "Usuario no encontrado." });

        var role = await _context.Roles.Include(r => r.IdPermisos)
            .FirstOrDefaultAsync(r => r.IdRol == dto.IdRol);
        if (role is null) return BadRequest(new { mensaje = "El rol seleccionado no existe." });

        var permissionCatalog = await _context.Permisos.AsNoTracking()
            .Select(p => new { p.IdPermiso, p.NombrePermiso }).ToListAsync();
        var catalogIds = permissionCatalog.Select(p => p.IdPermiso).ToList();
        var securityAdminIds = permissionCatalog
            .Where(p => p.NombrePermiso == RolesGestionar || p.NombrePermiso == PermisosGestionar)
            .Select(p => p.IdPermiso).ToHashSet();
        var requested = dto.PermisosHabilitados.ToHashSet();
        if (requested.Except(catalogIds).Any())
            return BadRequest(new { mensaje = "La selección contiene permisos inexistentes." });

        var inheritedIds = role.IdPermisos.Select(p => p.IdPermiso).ToHashSet();
        var afterPermissions = requested;
        var isSelf = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var callerId) && callerId == id;
        if (isSelf && !IsSecurityAdministrator(afterPermissions, securityAdminIds))
            return Conflict(new { mensaje = "No puedes quitarte tus propios permisos administrativos de roles y permisos." });

        var activeUsers = await _context.Usuarios.Where(u => u.Activo && u.IdUsuario != id)
            .Include(u => u.IdRolNavigation).ThenInclude(r => r.IdPermisos)
            .Include(u => u.UsuarioPermisos)
            .ToListAsync();
        var otherAdministrators = activeUsers.Count(u => IsSecurityAdministrator(
            EffectivePermissions(u.IdRolNavigation.IdPermisos.Select(p => p.IdPermiso).ToHashSet(),
                u.UsuarioPermisos.ToDictionary(p => p.IdPermiso, p => p.Permitido), catalogIds: catalogIds), securityAdminIds));
        if (otherAdministrators == 0 && !IsSecurityAdministrator(afterPermissions, securityAdminIds))
            return Conflict(new { mensaje = "No se puede retirar el acceso al último administrador funcional." });

        user.IdRol = role.IdRol;
        var existingOverrides = user.UsuarioPermisos.ToDictionary(p => p.IdPermiso);
        foreach (var permissionId in catalogIds)
        {
            var inherited = inheritedIds.Contains(permissionId);
            var desired = requested.Contains(permissionId);
            if (inherited != desired)
            {
                if (existingOverrides.TryGetValue(permissionId, out var existing)) existing.Permitido = desired;
                else user.UsuarioPermisos.Add(new UsuarioPermiso
                {
                    IdUsuario = user.IdUsuario,
                    IdPermiso = permissionId,
                    Permitido = desired
                });
            }
            else if (existingOverrides.TryGetValue(permissionId, out var redundant))
            {
                user.UsuarioPermisos.Remove(redundant);
                _context.UsuarioPermisos.Remove(redundant);
            }
        }

        try
        {
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex) when (ex is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure } ||
                                   ex is DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.SerializationFailure } })
        {
            return Conflict(new { mensaje = "La seguridad cambió de forma concurrente. Recarga la configuración e inténtalo nuevamente." });
        }
        return NoContent();
    }

    internal static HashSet<int> EffectivePermissions(HashSet<int> inherited,
        Dictionary<int, bool> overrides, IEnumerable<int>? explicitSelection = null,
        IEnumerable<int>? catalogIds = null)
    {
        if (explicitSelection is not null) return explicitSelection.ToHashSet();
        var effective = inherited.ToHashSet();
        foreach (var (id, allowed) in overrides)
        {
            if (allowed) effective.Add(id);
            else effective.Remove(id);
        }
        if (catalogIds is not null) effective.IntersectWith(catalogIds);
        return effective;
    }

    internal static bool IsSecurityAdministrator(IEnumerable<int> permissionIds, HashSet<int> securityAdminIds)
    {
        var granted = permissionIds.ToHashSet();
        return securityAdminIds.Count == 2 && securityAdminIds.All(granted.Contains);
    }
}
