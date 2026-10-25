using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class HabitoViewModel
{
    public int IdHabito { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un niño.")]
    [Display(Name = "Niño")]
    public int IdNino { get; set; }

    [StringLength(50)]
    [Display(Name = "Apetito")]
    public string? Apetito { get; set; }

    [StringLength(50)]
    [Display(Name = "Sueño")]
    public string? Sueno { get; set; }

    [StringLength(50)]
    [Display(Name = "Preferencia musical")]
    public string? PreferenciaMusica { get; set; }

    [Display(Name = "Succión del dedo")]
    public bool? SuccionDedo { get; set; }

    [Display(Name = "Uso de chupete")]
    public bool? UsoChupete { get; set; }

    [Display(Name = "Usa colchón")]
    public bool? UsaColchon { get; set; }

    [Display(Name = "Usa almohada")]
    public bool? UsaAlmohada { get; set; }

    [Display(Name = "Presenta berrinches")]
    public bool? PresentaBerrinches { get; set; }

    [StringLength(50)]
    [Display(Name = "Comportamiento")]
    public string? Comportamiento { get; set; }

    [StringLength(50)]
    [Display(Name = "Tipo de juego")]
    public string? TipoJuego { get; set; }

    [Display(Name = "Control de esfínteres")]
    public bool? ControlEsfinteres { get; set; }

    [Display(Name = "Miedos")]
    public string? Miedos { get; set; }

    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public string? NombreNino { get; set; }
    public List<SelectListItem> Ninos { get; set; } = [];
}
