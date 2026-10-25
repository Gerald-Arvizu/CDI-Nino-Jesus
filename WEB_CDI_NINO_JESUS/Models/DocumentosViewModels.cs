using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class DocumentoViewModel
{
    public int IdDocumento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una matrícula válida.")]
    [Display(Name = "Matrícula")]
    public int IdMatricula { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de documento válido.")]
    [Display(Name = "Tipo de documento")]
    public int IdTipoDocumento { get; set; }

    [Display(Name = "Entregado")]
    public bool Entregado { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de entrega")]
    public DateOnly? FechaEntrega { get; set; }

    [StringLength(300)]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }

    public string? NombreTipoDocumento { get; set; }
    public string? NombreNino { get; set; }
    public List<SelectListItem> Matriculas { get; set; } = [];
    public List<SelectListItem> TiposDocumento { get; set; } = [];
    public bool PuedeSeleccionarMatricula { get; set; }
    public bool PuedeSeleccionarTipoDocumento { get; set; }
}

public sealed class TipoDocumentoViewModel
{
    public int IdTipoDocumento { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre del tipo de documento.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string NombreDocumento { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Display(Name = "Obligatorio")]
    public bool Obligatorio { get; set; }
}
