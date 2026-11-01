using API_CDI_NINO_JESUS.Data;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Services;

internal static class SecurityAdminRules
{
    private const string RolesGestionar = ApiPermissions.RolesGestionar;
    private const string PermisosGestionar = ApiPermissions.PermisosGestionar;

    internal static HashSet<string> EffectivePermissions(Usuario user)
    {
        var permissions = user.IdRolNavigation.IdPermisos
            .Select(permission => permission.NombrePermiso)
            .ToHashSet(StringComparer.Ordinal);
        foreach (var userPermission in user.UsuarioPermisos)
        {
            if (userPermission.Permitido) permissions.Add(userPermission.Permiso.NombrePermiso);
            else permissions.Remove(userPermission.Permiso.NombrePermiso);
        }
        return permissions;
    }

    internal static bool IsFunctionalAdministrator(Usuario user) =>
        IsFunctionalAdministrator(EffectivePermissions(user));

    internal static bool IsFunctionalAdministrator(IEnumerable<string> permissions)
    {
        var set = permissions.ToHashSet(StringComparer.Ordinal);
        return set.Contains(RolesGestionar) && set.Contains(PermisosGestionar);
    }

    internal static async Task<bool> HasOtherActiveAdministratorAsync(CdiNinoJesusContext context, int excludedUserId)
    {
        var users = await context.Usuarios.AsNoTracking()
            .Where(user => user.Activo && user.IdUsuario != excludedUserId)
            .Include(user => user.IdRolNavigation).ThenInclude(role => role.IdPermisos)
            .Include(user => user.UsuarioPermisos).ThenInclude(userPermission => userPermission.Permiso)
            .ToListAsync();
        return users.Any(IsFunctionalAdministrator);
    }
}
