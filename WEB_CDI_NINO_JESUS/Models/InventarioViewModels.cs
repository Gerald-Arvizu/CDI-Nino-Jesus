using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class ProductoViewModel
{
    public int IdProducto { get; set; }

    [Required, StringLength(10)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required, StringLength(150)]
    [Display(Name = "Nombre del producto")]
    public string NombreProducto { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Unidad de medida")]
    public string UnidadMedida { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Presentación")]
    public string Presentacion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad de presentación debe ser mayor que cero.")]
    [Display(Name = "Cantidad por presentación")]
    public int CantidadPresentacion { get; set; } = 1;

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    [Display(Name = "Stock mínimo")]
    public int StockMinimo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    [Display(Name = "Categoría")]
    public int IdCategoria { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    public List<int>? IdColores { get; set; } = [];
    public List<ColorInventarioViewModel> Colores { get; set; } = [];
    public List<ColorInventarioViewModel> IdColors { get; set; } = [];

    public string? NombreCategoria { get; set; }
    public List<CategoriaProductoViewModel> Categorias { get; set; } = [];
}

public sealed class CategoriaProductoViewModel
{
    public int IdCategoria { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Nombre de la categoría")]
    public string NombreCategoria { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Display(Name = "Activa")]
    public bool Activo { get; set; } = true;

    public int? TotalProductos { get; set; }
}

public sealed class ColorInventarioViewModel
{
    public int IdColor { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Nombre del color")]
    public string NombreColor { get; set; } = string.Empty;

    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Use un código hexadecimal válido, por ejemplo #FF0000.")]
    [StringLength(7)]
    [Display(Name = "Código hexadecimal")]
    public string? CodigoHex { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

public sealed class MovimientoInventarioViewModel
{
    public int IdMovimiento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int IdProducto { get; set; }

    public int? IdColor { get; set; }

    public int IdUsuario { get; set; }

    [Required, RegularExpression("^(ENTRADA|SALIDA)$", ErrorMessage = "Seleccione ENTRADA o SALIDA.")]
    [StringLength(10)]
    [Display(Name = "Tipo de movimiento")]
    public string TipoMovimiento { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de paquetes no puede ser negativa.")]
    [Display(Name = "Cantidad de paquetes")]
    public int CantidadPaquetes { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de unidades no puede ser negativa.")]
    [Display(Name = "Cantidad de unidades")]
    public int CantidadUnidades { get; set; }

    [Required]
    [Display(Name = "Fecha del movimiento")]
    public DateTime FechaMovimiento { get; set; } = DateTime.Now;

    [StringLength(300)]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }

    public string? NombreProducto { get; set; }
    public string? CodigoProducto { get; set; }
    public string? NombreColor { get; set; }
    public ColorInventarioViewModel? IdColorNavigation { get; set; }
    public List<ColorInventarioViewModel> Colores { get; set; } = [];
    public List<ProductoViewModel> Productos { get; set; } = [];
}

public sealed class StockInventarioViewModel
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public string NombreCategoria { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int? IdColor { get; set; }
    public string UnidadMedida { get; set; } = string.Empty;
    public string Presentacion { get; set; } = string.Empty;
    public decimal CantidadPresentacion { get; set; }
    public decimal Existencia { get; set; }
    public int StockMinimo { get; set; }
    public string Estado { get; set; } = string.Empty;

    public bool PuedeDesglosarExistencia => CantidadPresentacion > 0 && Existencia >= 0;
    public decimal PresentacionesCompletas => PuedeDesglosarExistencia
        ? Math.Floor(Existencia / CantidadPresentacion)
        : 0;
    public decimal UnidadesRestantes => PuedeDesglosarExistencia
        ? Existencia - PresentacionesCompletas * CantidadPresentacion
        : 0;
    public string ExistenciaEnPresentaciones => PuedeDesglosarExistencia
        ? $"{PresentacionesCompletas:0.###} {Presentacion} + {UnidadesRestantes:0.###} {UnidadMedida}"
        : $"{Existencia} {UnidadMedida}";
}
