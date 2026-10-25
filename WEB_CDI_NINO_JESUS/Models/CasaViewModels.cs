using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class CasaViewModel
{
    public int IdCasa { get; set; }
    public int IdMatricula { get; set; }
    public string TipoCasa { get; set; } = string.Empty;
    public string TituloPropiedad { get; set; } = string.Empty;
    public string EstadoCasa { get; set; } = string.Empty;
}

public sealed class CasaFormViewModel
{
    public int IdCasa { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Indica una matrícula válida.")]
    [Display(Name = "Matrícula")]
    public int IdMatricula { get; set; }

    [Required(ErrorMessage = "Indica el tipo de casa.")]
    [Display(Name = "Tipo de casa")]
    public string TipoCasa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica el título de propiedad.")]
    [Display(Name = "Título de propiedad")]
    public string TituloPropiedad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica el estado de la casa.")]
    [Display(Name = "Estado de la casa")]
    public string EstadoCasa { get; set; } = string.Empty;
}

public sealed class CasasMatriculaViewModel
{
    public List<CasaViewModel> Casas { get; set; } = [];
    public string? Error { get; set; }
}
