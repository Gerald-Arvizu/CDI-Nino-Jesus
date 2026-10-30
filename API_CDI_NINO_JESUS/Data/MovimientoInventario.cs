using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class MovimientoInventario
{
    public int IdMovimiento { get; set; }

    public int IdProducto { get; set; }

    public int? IdColor { get; set; }

    public int IdUsuario { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public int CantidadPaquetes { get; set; }

    public int CantidadUnidades { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string? Observacion { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Color? IdColorNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
