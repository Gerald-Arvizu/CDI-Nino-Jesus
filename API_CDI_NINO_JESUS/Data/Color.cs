using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Color
{
    public int IdColor { get; set; }

    public string NombreColor { get; set; } = null!;

    public string? CodigoHex { get; set; }

    public bool Activo { get; set; } = true;

    public virtual ICollection<Producto> IdProductos { get; set; } = new List<Producto>();
}
