using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class NinoViewModel
{
    public int IdNino { get; set; }

    [Required(ErrorMessage = "Ingrese los nombres del niño.")]
    [StringLength(100)]
    [Display(Name = "Nombres")]
    public string NombreNino { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los apellidos del niño.")]
    [StringLength(100)]
    [Display(Name = "Apellidos")]
    public string ApellidoNino { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Nombre conocido (opcional)")]
    public string? NombreConocido { get; set; }

    [Required(ErrorMessage = "Ingrese el lugar de nacimiento.")]
    [StringLength(150)]
    [Display(Name = "Lugar de nacimiento")]
    public string LugarNacimiento { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Departamento de nacimiento")]
    public string? DepartamentoNacimiento { get; set; }

    [StringLength(100)]
    [Display(Name = "Municipio de nacimiento")]
    public string? MunicipioNacimiento { get; set; }

    [Required(ErrorMessage = "Seleccione la fecha de nacimiento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    [Required(ErrorMessage = "Ingrese la dirección.")]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = string.Empty;

    [Display(Name = "¿Tiene hermanos?")]
    public bool TieneHermanos { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser cero o mayor.")]
    [Display(Name = "Hermanos menores de 7 años")]
    public int? HermanosMenores7 { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser cero o mayor.")]
    [Display(Name = "Hermanos de 7 años o más")]
    public int? HermanosMayores7 { get; set; }

    [Display(Name = "Registro activo")]
    public bool Activo { get; set; } = true;
}
