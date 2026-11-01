using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class SeguridadUsuarioResumenViewModel
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public bool Activo { get; set; }
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = string.Empty;
}

public sealed class SeguridadPermisoViewModel
{
    public int IdPermiso { get; set; }
    public string NombrePermiso { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool HeredadoPorRol { get; set; }
    public bool? PermisoDirecto { get; set; }
    public bool Permitido { get; set; }
}

public sealed class SeguridadRolViewModel
{
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public List<int> IdPermisos { get; set; } = [];
}

public sealed class SeguridadUsuarioEditarViewModel
{
    public int IdUsuario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string NombreRolActual { get; set; } = string.Empty;
    public bool Activo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un rol existente.")]
    public int IdRol { get; set; }

    public List<int> PermisosHabilitados { get; set; } = [];
    public List<SeguridadPermisoViewModel> Permisos { get; set; } = [];
    public List<SeguridadRolViewModel> Roles { get; set; } = [];
    public Dictionary<string, List<SeguridadPermisoViewModel>> PermisosPorModulo { get; set; } = [];
}
