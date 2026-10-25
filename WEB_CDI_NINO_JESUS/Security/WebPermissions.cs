using System.Security.Claims;

namespace WEB_CDI_NINO_JESUS.Security;

public static class WebPermissions
{
    public const string ClaimType = "permiso";
    public const string PersonalAccess = "personal.acceso";

    public const string UsuariosVer = "usuarios.ver";
    public const string UsuariosCrear = "usuarios.crear";
    public const string UsuariosEditar = "usuarios.editar";
    public const string UsuariosEliminar = "usuarios.eliminar";
    public const string RolesVer = "roles.ver";
    public const string RolesGestionar = "roles.gestionar";
    public const string PermisosVer = "permisos.ver";
    public const string PermisosGestionar = "permisos.gestionar";

    public const string EmpleadosVer = "empleados.ver";
    public const string EmpleadosCrear = "empleados.crear";
    public const string EmpleadosEditar = "empleados.editar";
    public const string EmpleadosEliminar = "empleados.eliminar";
    public const string ContratosVer = "contratos.ver";
    public const string ContratosGestionar = "contratos.gestionar";
    public const string SolicitudesEmpleoVer = "solicitudes_empleo.ver";
    public const string SolicitudesEmpleoGestionar = "solicitudes_empleo.gestionar";
    public const string RetirosVer = "retiros.ver";
    public const string RetirosGestionar = "retiros.gestionar";

    public const string NinosVer = "ninos.ver";
    public const string NinosGestionar = "ninos.gestionar";
    public const string MatriculasVer = "matriculas.ver";
    public const string MatriculasGestionar = "matriculas.gestionar";
    public const string FamiliaresVer = "familiares.ver";
    public const string FamiliaresGestionar = "familiares.gestionar";
    public const string ResponsablesVer = "responsables.ver";
    public const string ResponsablesGestionar = "responsables.gestionar";
    public const string ContactosEmergenciaVer = "contactos_emergencia.ver";
    public const string ContactosEmergenciaGestionar = "contactos_emergencia.gestionar";

    public const string SaludVer = "salud.ver";
    public const string SaludGestionar = "salud.gestionar";
    public const string VacunasVer = "vacunas.ver";
    public const string VacunasGestionar = "vacunas.gestionar";
    public const string HabitosVer = "habitos.ver";
    public const string HabitosGestionar = "habitos.gestionar";

    public const string ProductosVer = "productos.ver";
    public const string ProductosGestionar = "productos.gestionar";
    public const string CategoriasVer = "categorias.ver";
    public const string CategoriasGestionar = "categorias.gestionar";
    public const string MovimientosInventarioVer = "movimientos_inventario.ver";
    public const string MovimientosInventarioGestionar = "movimientos_inventario.gestionar";

    public const string DocumentosVer = "documentos.ver";
    public const string DocumentosGestionar = "documentos.gestionar";
    public const string TiposDocumentoVer = "tipos_documento.ver";
    public const string TiposDocumentoGestionar = "tipos_documento.gestionar";

    public static IReadOnlyCollection<string> All { get; } =
    [
        UsuariosVer, UsuariosCrear, UsuariosEditar, UsuariosEliminar,
        RolesVer, RolesGestionar, PermisosVer, PermisosGestionar,
        EmpleadosVer, EmpleadosCrear, EmpleadosEditar, EmpleadosEliminar,
        ContratosVer, ContratosGestionar,
        SolicitudesEmpleoVer, SolicitudesEmpleoGestionar,
        RetirosVer, RetirosGestionar,
        NinosVer, NinosGestionar,
        MatriculasVer, MatriculasGestionar,
        FamiliaresVer, FamiliaresGestionar,
        ResponsablesVer, ResponsablesGestionar,
        ContactosEmergenciaVer, ContactosEmergenciaGestionar,
        SaludVer, SaludGestionar,
        VacunasVer, VacunasGestionar,
        HabitosVer, HabitosGestionar,
        ProductosVer, ProductosGestionar,
        CategoriasVer, CategoriasGestionar,
        MovimientosInventarioVer, MovimientosInventarioGestionar,
        DocumentosVer, DocumentosGestionar,
        TiposDocumentoVer, TiposDocumentoGestionar
    ];

    public static IReadOnlyCollection<string> PersonalSections { get; } =
    [
        EmpleadosVer,
        ContratosVer,
        SolicitudesEmpleoVer,
        RetirosVer
    ];
}

public static class ClaimsPrincipalPermissionExtensions
{
    public static bool HasPermission(
        this ClaimsPrincipal principal,
        string permission)
    {
        return principal.HasClaim(WebPermissions.ClaimType, permission);
    }

    public static bool HasAnyPermission(
        this ClaimsPrincipal principal,
        IEnumerable<string> permissions)
    {
        return permissions.Any(principal.HasPermission);
    }
}
