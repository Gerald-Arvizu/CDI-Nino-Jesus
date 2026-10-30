using System.ComponentModel.DataAnnotations;

namespace API_CDI_NINO_JESUS.DTOs;

public sealed class ColorCreateDto
{
    [Required, StringLength(50)]
    public string NombreColor { get; set; } = string.Empty;

    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    [StringLength(7)]
    public string? CodigoHex { get; set; }

    public bool Activo { get; set; } = true;
}
