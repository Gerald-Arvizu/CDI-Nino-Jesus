namespace API_CDI_NINO_JESUS.DTOs;

public sealed record SeguridadUsuarioResumenDto(
    int IdUsuario,
    string Nombre,
    string Apellido,
    string Usuario,
    string? Correo,
    bool Activo,
    int IdRol,
    string NombreRol);

public sealed record SeguridadPermisoDto(
    int IdPermiso,
    string NombrePermiso,
    string? Descripcion,
    bool HeredadoPorRol,
    bool? PermisoDirecto,
    bool Permitido);

public sealed record SeguridadUsuarioDetalleDto(
    SeguridadUsuarioResumenDto Usuario,
    IReadOnlyList<SeguridadPermisoDto> Permisos);

public sealed class ActualizarSeguridadUsuarioDto
{
    public int IdRol { get; set; }
    public List<int> PermisosHabilitados { get; set; } = [];
}
