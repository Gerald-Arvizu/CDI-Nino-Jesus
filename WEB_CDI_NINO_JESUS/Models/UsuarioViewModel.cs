using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class UsuarioViewModel
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Usuario1 { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public bool Activo { get; set; }
    public int IdRol { get; set; }
}

public sealed class UsuarioFormViewModel
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Escriba el nombre.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba el apellido.")]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba el nombre de usuario.")]
    [Display(Name = "Nombre de usuario")]
    public string Usuario1 { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Escriba un correo válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [Required(ErrorMessage = "Escriba la contraseña que se asignará al usuario.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El IdRol debe ser mayor que cero.")]
    [Display(Name = "IdRol")]
    public int IdRol { get; set; }

    [Display(Name = "Cuenta activa")]
    public bool Activo { get; set; } = true;
}
