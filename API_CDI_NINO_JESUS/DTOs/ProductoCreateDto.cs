namespace API_CDI_NINO_JESUS.DTOs;

public class ProductoCreateDto
{
    public string Codigo { get; set; } = null!;

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public string Presentacion { get; set; } = null!;

    public int CantidadPresentacion { get; set; }

    public int StockMinimo { get; set; }

    public int IdCategoria { get; set; }

    public bool Activo { get; set; }

    public List<int>? IdColores { get; set; } = [];
}
