using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class PostulacionPublicaViewModel
{
    [Required(ErrorMessage = "Ingrese sus nombres y apellidos.")]
    [StringLength(150)]
    [Display(Name = "Nombres y apellidos")]
    public string NombresApellidos { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Lugar de nacimiento")]
    public string? LugarNacimiento { get; set; }

    [Display(Name = "Fecha de nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    [StringLength(300)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Display(Name = "Cédula")]
    public string? Cedula { get; set; }

    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [StringLength(50)]
    [Display(Name = "Estado civil")]
    public string? EstadoCivil { get; set; }

    [StringLength(150)]
    [Display(Name = "Profesión u oficio")]
    public string? ProfesionOficio { get; set; }

    [StringLength(150)]
    [Display(Name = "Nombre del cónyuge")]
    public string? NombreConyuge { get; set; }

    [StringLength(150)]
    [Display(Name = "Ocupación del cónyuge")]
    public string? OcupacionConyuge { get; set; }

    [StringLength(200)]
    [Display(Name = "Lugar de trabajo del cónyuge")]
    public string? LugarTrabajoConyuge { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cargo disponible.")]
    [Display(Name = "Cargo al que aplica")]
    public int IdCargo { get; set; }

    public List<CargoViewModel> Cargos { get; set; } = [];
}
