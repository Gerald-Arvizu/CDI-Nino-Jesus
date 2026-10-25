using System.ComponentModel.DataAnnotations;

namespace API_CDI_NINO_JESUS.DTOs;

public sealed class PostulacionPublicaSolicitudDto
{
    [Required(ErrorMessage = "Ingrese sus nombres y apellidos.")]
    [StringLength(150)]
    public string NombresApellidos { get; set; } = string.Empty;

    [StringLength(150)]
    public string? LugarNacimiento { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [StringLength(300)]
    public string? Direccion { get; set; }

    public string? Cedula { get; set; }

    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    public string? Correo { get; set; }

    [StringLength(50)]
    public string? EstadoCivil { get; set; }

    [StringLength(150)]
    public string? ProfesionOficio { get; set; }

    [StringLength(150)]
    public string? NombreConyuge { get; set; }

    [StringLength(150)]
    public string? OcupacionConyuge { get; set; }

    [StringLength(200)]
    public string? LugarTrabajoConyuge { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cargo disponible.")]
    public int IdCargo { get; set; }
}
