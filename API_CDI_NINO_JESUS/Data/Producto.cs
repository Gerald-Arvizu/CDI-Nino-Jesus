using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Codigo { get; set; } = null!;

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public string Presentacion { get; set; } = null!;

    public int CantidadPresentacion { get; set; }

    public int StockMinimo { get; set; }

    public int IdCategoria { get; set; }

    public bool Activo { get; set; }

    public virtual CategoriaProducto IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<MovimientoInventario> MovimientoInventarios { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<Color> IdColors { get; set; } = new List<Color>();
}
