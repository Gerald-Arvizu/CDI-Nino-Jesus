namespace API_CDI_NINO_JESUS.Data;

public sealed class UsuarioPermiso
{
    public int IdUsuario { get; set; }
    public int IdPermiso { get; set; }
    public bool Permitido { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public Permiso Permiso { get; set; } = null!;
}
