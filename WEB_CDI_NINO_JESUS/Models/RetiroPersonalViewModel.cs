using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class RetiroPersonalViewModel
{
    public int IdPersonaRetiro { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una matrícula válida.")]
    [Display(Name = "Matrícula")]
    public int IdMatricula { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el apellido.")]
    [StringLength(100)]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el parentesco.")]
    [StringLength(50)]
    [Display(Name = "Parentesco")]
    public string Parentesco { get; set; } = string.Empty;

    [StringLength(8, ErrorMessage = "El teléfono admite hasta 8 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(100)]
    [Display(Name = "Horario de retiro")]
    public string? HorarioRetiro { get; set; }

    [Display(Name = "Está autorizada para retirar")]
    public bool EsAutorizada { get; set; } = true;

    [StringLength(300)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    // Datos de presentación derivados de Matrícula → Niño; no forman parte del DTO de escritura.
    public string? NombreNino { get; set; }
    public DateOnly? FechaMatricula { get; set; }
    public string? AreaCdi { get; set; }
    public string? Nivel { get; set; }
    public List<SelectListItem> Matriculas { get; set; } = [];
    public string? AdvertenciaMatriculas { get; set; }
}
