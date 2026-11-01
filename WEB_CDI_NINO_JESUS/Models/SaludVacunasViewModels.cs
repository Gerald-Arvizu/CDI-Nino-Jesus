using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class SaludViewModel
{
    public int IdSalud { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un niño.")]
    [Display(Name = "Niño")]
    public int IdNino { get; set; }

    [StringLength(20)]
    [Display(Name = "Nacimiento a término")]
    public string? NacimientoTermino { get; set; }

    [StringLength(50)]
    [Display(Name = "Tipo de parto")]
    public string? TipoParto { get; set; }

    [Display(Name = "Lloró al nacer")]
    public bool? LloroAlNacer { get; set; }

    [Display(Name = "Enfermedades")]
    public string? Enfermedades { get; set; }

    [Display(Name = "Alergias")]
    public bool? Alergias { get; set; }

    [StringLength(150)]
    [Display(Name = "Tipo de alergia")]
    public string? TipoAlergia { get; set; }

    [Display(Name = "Discapacidad")]
    public bool? Discapacidad { get; set; }

    [StringLength(150)]
    [Display(Name = "Tipo de discapacidad")]
    public string? TipoDiscapacidad { get; set; }

    [Display(Name = "Cuidados por enfermedad")]
    public string? CuidadosEnfermedad { get; set; }

    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }
    public string? NombreNino { get; set; }
}

public sealed class SaludDetalleViewModel
{
    public int IdNino { get; set; }
    public string? NombreNino { get; set; }
    public SaludViewModel? Salud { get; set; }
    public string? Error { get; set; }
}

public sealed class VacunaViewModel
{
    public int IdVacuna { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre de la vacuna.")]
    [StringLength(100)]
    [Display(Name = "Nombre de la vacuna")]
    public string NombreVacuna { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }
}

public sealed class NinoVacunaViewModel
{
    [Range(1, int.MaxValue)]
    public int IdNino { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una vacuna.")]
    [Display(Name = "Vacuna")]
    public int IdVacuna { get; set; }

    [Range(1, 100, ErrorMessage = "La dosis debe estar entre 1 y 100.")]
    [Display(Name = "Número de dosis")]
    public int NumeroDosis { get; set; } = 1;

    [Display(Name = "Aplicada")]
    public bool Aplicada { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de aplicación")]
    public DateOnly? FechaAplicacion { get; set; }

    [StringLength(300)]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }

    public string? NombreVacuna { get; set; }
    public string? DescripcionVacuna { get; set; }
    public List<SelectListItem> Vacunas { get; set; } = [];
}

public sealed class NinoVacunasIndexViewModel
{
    public int IdNino { get; set; }
    public string? NombreNino { get; set; }
    public string? Busqueda { get; set; }
    public string? Aplicada { get; set; }
    public List<NinoVacunaViewModel> Registros { get; set; } = [];
    public string? Error { get; set; }
}

public sealed class VacunaDetalleViewModel
{
    public VacunaViewModel Vacuna { get; set; } = new();
    public string? Error { get; set; }
}
