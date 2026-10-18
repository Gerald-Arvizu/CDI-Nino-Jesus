namespace API_CDI_NINO_JESUS.DTOs;

public class UsuarioCreateDto
{
    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Usuario1 { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string? Correo { get; set; }

    public bool Activo { get; set; }

    public int IdRol { get; set; }
}