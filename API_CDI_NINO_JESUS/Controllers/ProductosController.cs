using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ProductosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Productos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
    {
        return await _context.Productos
            .AsNoTracking()
            .Include(p => p.IdColors)
            .ToListAsync();
    }

    // GET: api/Productos/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<Producto>> GetProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .Include(p => p.IdColors)
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }
        return producto;
    }

    [HttpGet("{id:int}/colores")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<IEnumerable<Color>>> GetColoresProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .Include(p => p.IdColors)
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        return producto is null
            ? NotFound(new { mensaje = "Producto no encontrado." })
            : Ok(producto.IdColors.OrderBy(c => c.NombreColor));
    }

    [HttpGet("stock")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<IEnumerable<object>>> GetStock([FromQuery] string? buscar, [FromQuery] int? idCategoria, [FromQuery] int? idColor)
    {
        var query = _context.Productos.AsNoTracking().Include(p => p.IdCategoriaNavigation).Include(p => p.IdColors).AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar))
            query = query.Where(p => EF.Functions.ILike(p.NombreProducto, $"%{buscar.Trim()}%") || EF.Functions.ILike(p.Codigo, $"%{buscar.Trim()}%"));
        if (idCategoria.HasValue) query = query.Where(p => p.IdCategoria == idCategoria.Value);
        if (idColor.HasValue) query = query.Where(p => p.IdColors.Any(c => c.IdColor == idColor.Value));

        var products = await query.OrderBy(p => p.NombreProducto).ToListAsync();
        var movementRows = await (from m in _context.MovimientoInventarios.AsNoTracking()
            join p in _context.Productos.AsNoTracking() on m.IdProducto equals p.IdProducto
            group new { m, p } by new { m.IdProducto, m.IdColor } into g
            select new { g.Key.IdProducto, g.Key.IdColor, Total = g.Sum(x => (long)(x.m.TipoMovimiento == "ENTRADA" ? 1 : -1) * ((long)x.m.CantidadPaquetes * x.p.CantidadPresentacion + x.m.CantidadUnidades)) })
            .ToListAsync();

        var rows = products.SelectMany(p =>
        {
            var colors = p.IdColors.OrderBy(c => c.NombreColor).ToList();
            var forProduct = movementRows.Where(m => m.IdProducto == p.IdProducto).ToList();
            var selectedColors = idColor.HasValue ? colors.Where(c => c.IdColor == idColor.Value).ToList() : colors;
            var result = selectedColors.Select(c => new { p.IdProducto, p.Codigo, p.NombreProducto, NombreCategoria = p.IdCategoriaNavigation.NombreCategoria, Color = c.NombreColor, IdColor = (int?)c.IdColor, p.UnidadMedida, p.Presentacion, p.CantidadPresentacion, Existencia = forProduct.Where(m => m.IdColor == c.IdColor).Sum(m => m.Total), p.StockMinimo, Estado = forProduct.Where(m => m.IdColor == c.IdColor).Sum(m => m.Total) <= p.StockMinimo ? "BAJO" : "NORMAL" }).ToList();
            var legacy = forProduct.Where(m => m.IdColor == null).Sum(m => m.Total);
            if (!idColor.HasValue && (legacy != 0 || colors.Count == 0))
                result.Add(new { p.IdProducto, p.Codigo, p.NombreProducto, NombreCategoria = p.IdCategoriaNavigation.NombreCategoria, Color = colors.Count == 0 ? "â€”" : "HistÃ³rico sin variante", IdColor = (int?)null, p.UnidadMedida, p.Presentacion, p.CantidadPresentacion, Existencia = legacy, p.StockMinimo, Estado = legacy <= p.StockMinimo ? "BAJO" : "NORMAL" });
            return result;
        }).ToList();
        return Ok(rows);
    }

    // POST: api/Productos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<ActionResult<Producto>> PostProducto(
        ProductoCreateDto dto)
    {
        // Verificar que la categorÃ­a exista
        var categoriaExiste = await _context.CategoriaProductos
            .AnyAsync(c => c.IdCategoria == dto.IdCategoria);

        if (!categoriaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La categorÃ­a indicada no existe."
            });
        }

        var producto = new Producto
        {
            Codigo = dto.Codigo,
            NombreProducto = dto.NombreProducto,
            Descripcion = dto.Descripcion,
            UnidadMedida = dto.UnidadMedida,
            Presentacion = dto.Presentacion,
            CantidadPresentacion = dto.CantidadPresentacion,
            StockMinimo = dto.StockMinimo,
            IdCategoria = dto.IdCategoria,
            Activo = dto.Activo
        };

        var idColores = dto.IdColores ?? [];
        var colores = await _context.Colors.Where(c => idColores.Contains(c.IdColor) && c.Activo).ToListAsync();
        if (colores.Count != idColores.Distinct().Count()) return BadRequest(new { mensaje = "Uno o mÃ¡s colores no existen." });
        producto.IdColors = colores;

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetProducto),
            new { id = producto.IdProducto },
            producto
        );
    }

    // PUT: api/Productos/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> PutProducto(
        int id,
        ProductoCreateDto dto)
    {
        var producto = await _context.Productos
            .Include(p => p.IdColors)
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        // Verificar que la categorÃ­a exista
        var categoriaExiste = await _context.CategoriaProductos
            .AnyAsync(c => c.IdCategoria == dto.IdCategoria);

        if (!categoriaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La categorÃ­a indicada no existe."
            });
        }

        if (dto.CantidadPresentacion != producto.CantidadPresentacion
            && await _context.MovimientoInventarios.AnyAsync(m => m.IdProducto == id))
        {
            return BadRequest(new { mensaje = "No se puede cambiar el factor de presentación porque los movimientos históricos usan ese factor. Registre un nuevo producto para otra conversión." });
        }
        producto.Codigo = dto.Codigo;
        producto.NombreProducto = dto.NombreProducto;
        producto.Descripcion = dto.Descripcion;
        producto.UnidadMedida = dto.UnidadMedida;
        producto.Presentacion = dto.Presentacion;
        producto.CantidadPresentacion = dto.CantidadPresentacion;
        producto.StockMinimo = dto.StockMinimo;
        producto.IdCategoria = dto.IdCategoria;
        producto.Activo = dto.Activo;

        var idColores = dto.IdColores ?? [];
        var colores = await _context.Colors.Where(c => idColores.Contains(c.IdColor)).ToListAsync();
        if (colores.Count != idColores.Distinct().Count()) return BadRequest(new { mensaje = "Uno o mÃ¡s colores no existen." });
        var coloresInactivosNuevos = colores.Any(c => !c.Activo && producto.IdColors.All(actual => actual.IdColor != c.IdColor));
        if (coloresInactivosNuevos) return BadRequest(new { mensaje = "No se pueden asociar colores inactivos a un producto." });
        var removedColorIds = producto.IdColors.Select(c => c.IdColor).Except(idColores).ToList();
        if (removedColorIds.Count > 0 && await _context.MovimientoInventarios.AnyAsync(m => m.IdProducto == id && m.IdColor.HasValue && removedColorIds.Contains(m.IdColor.Value)))
            return BadRequest(new { mensaje = "No se puede quitar un color que ya tiene movimientos asociados." });
        producto.IdColors = colores;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Productos/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> DeleteProducto(int id)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
