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
            .ToListAsync();
    }

    // GET: api/Productos/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<Producto>> GetProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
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

    // POST: api/Productos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<ActionResult<Producto>> PostProducto(
        ProductoCreateDto dto)
    {
        // Verificar que la categoría exista
        var categoriaExiste = await _context.CategoriaProductos
            .AnyAsync(c => c.IdCategoria == dto.IdCategoria);

        if (!categoriaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La categoría indicada no existe."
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
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        // Verificar que la categoría exista
        var categoriaExiste = await _context.CategoriaProductos
            .AnyAsync(c => c.IdCategoria == dto.IdCategoria);

        if (!categoriaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La categoría indicada no existe."
            });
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