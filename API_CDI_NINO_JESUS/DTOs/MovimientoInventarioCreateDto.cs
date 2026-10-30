namespace API_CDI_NINO_JESUS.DTOs;

public class MovimientoInventarioCreateDto
{
    public int IdProducto { get; set; }

    public int? IdColor { get; set; }

    public int IdUsuario { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public int CantidadPaquetes { get; set; }

    public int CantidadUnidades { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string? Observacion { get; set; }
}
