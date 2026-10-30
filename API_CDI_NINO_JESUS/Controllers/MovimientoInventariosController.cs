using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientoInventariosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public MovimientoInventariosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/MovimientoInventarios
    [HttpGet]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioVer)]
    public async Task<ActionResult<IEnumerable<MovimientoInventario>>> GetMovimientos([FromQuery] string? buscar, [FromQuery] string? tipo, [FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta, [FromQuery] int? idUsuario, [FromQuery] int? idColor)
    {
        var query = _context.MovimientoInventarios.AsNoTracking().Include(m => m.IdColorNavigation).Include(m => m.IdProductoNavigation).AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar)) query = query.Where(m => EF.Functions.ILike(m.IdProductoNavigation.NombreProducto, $"%{buscar.Trim()}%") || EF.Functions.ILike(m.IdProductoNavigation.Codigo, $"%{buscar.Trim()}%"));
        if (tipo is "ENTRADA" or "SALIDA") query = query.Where(m => m.TipoMovimiento == tipo);
        if (fechaDesde.HasValue) query = query.Where(m => m.FechaMovimiento >= fechaDesde.Value.Date);
        if (fechaHasta.HasValue) query = query.Where(m => m.FechaMovimiento < fechaHasta.Value.Date.AddDays(1));
        if (idUsuario is > 0) query = query.Where(m => m.IdUsuario == idUsuario.Value);
        if (idColor.HasValue) query = query.Where(m => m.IdColor == idColor.Value);
        return await query.OrderByDescending(m => m.FechaMovimiento).ThenByDescending(m => m.IdMovimiento).ToListAsync();
    }

    // GET: api/MovimientoInventarios/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioVer)]
    public async Task<ActionResult<MovimientoInventario>> GetMovimiento(int id)
    {
        var movimiento = await _context.MovimientoInventarios
            .AsNoTracking()
            .Include(m => m.IdColorNavigation)
            .FirstOrDefaultAsync(m => m.IdMovimiento == id);

        if (movimiento == null)
        {
            return NotFound(new
            {
                mensaje = "Movimiento de inventario no encontrado."
            });
        }

        return movimiento;
    }

    // POST: api/MovimientoInventarios
    [HttpPost]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioGestionar)]
    public async Task<ActionResult<MovimientoInventario>> PostMovimiento(
        MovimientoInventarioCreateDto dto)
    {
        if (dto.TipoMovimiento is not ("ENTRADA" or "SALIDA") || dto.CantidadPaquetes < 0 || dto.CantidadUnidades < 0 || (dto.CantidadPaquetes == 0 && dto.CantidadUnidades == 0))
            return BadRequest(new { mensaje = "Tipo o cantidades inválidos. Registre al menos una cantidad positiva." });
        // Verificar que el producto exista
        var producto = await _context.Productos.Include(p => p.IdColors).FirstOrDefaultAsync(p => p.IdProducto == dto.IdProducto);
        if (producto is null)
        {
            return BadRequest(new
            {
                mensaje = "El producto indicado no existe."
            });
        }

        if (producto.IdColors.Count == 0 && dto.IdColor.HasValue)
            return BadRequest(new { mensaje = "El producto no tiene variantes de color." });
        if (producto.IdColors.Count > 0 && (!dto.IdColor.HasValue || producto.IdColors.All(c => c.IdColor != dto.IdColor.Value)))
            return BadRequest(new { mensaje = "Seleccione un color asociado al producto." });

        // Verificar que el usuario exista
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.IdUsuario == dto.IdUsuario);

        if (!usuarioExiste)
        {
            return BadRequest(new
            {
                mensaje = "El usuario indicado no existe."
            });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT id_producto FROM producto WHERE id_producto = {dto.IdProducto} FOR UPDATE");
        if (dto.TipoMovimiento == "SALIDA")
        {
            var movimientos = _context.MovimientoInventarios.AsNoTracking().Where(m => m.IdProducto == dto.IdProducto && m.IdColor == dto.IdColor);
            var stock = await movimientos.SumAsync(m => (long)(m.TipoMovimiento == "ENTRADA" ? 1 : -1) * ((long)m.CantidadPaquetes * producto.CantidadPresentacion + m.CantidadUnidades));
            var solicitado = (long)dto.CantidadPaquetes * producto.CantidadPresentacion + dto.CantidadUnidades;
            if (solicitado > stock) return BadRequest(new { mensaje = $"La salida supera la existencia disponible ({stock})." });
        }

        var movimiento = new MovimientoInventario
        {
            IdProducto = dto.IdProducto,
            IdColor = dto.IdColor,
            IdUsuario = dto.IdUsuario,
            TipoMovimiento = dto.TipoMovimiento,
            CantidadPaquetes = dto.CantidadPaquetes,
            CantidadUnidades = dto.CantidadUnidades,
            FechaMovimiento = dto.FechaMovimiento,
            Observacion = dto.Observacion
        };

        _context.MovimientoInventarios.Add(movimiento);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return CreatedAtAction(
            nameof(GetMovimiento),
            new { id = movimiento.IdMovimiento },
            movimiento
        );
    }

    // PUT: api/MovimientoInventarios/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> PutMovimiento(
        int id,
        MovimientoInventarioCreateDto dto)
    {
        var movimiento = await _context.MovimientoInventarios.FirstOrDefaultAsync(m => m.IdMovimiento == id);

        if (movimiento == null)
        {
            return NotFound(new
            {
                mensaje = "Movimiento de inventario no encontrado."
            });
        }

        if (dto.TipoMovimiento is not ("ENTRADA" or "SALIDA") || dto.CantidadPaquetes < 0 || dto.CantidadUnidades < 0 || (dto.CantidadPaquetes == 0 && dto.CantidadUnidades == 0))
            return BadRequest(new { mensaje = "Tipo o cantidades inválidos." });
        var producto = await _context.Productos.Include(p => p.IdColors).FirstOrDefaultAsync(p => p.IdProducto == dto.IdProducto);
        if (producto is null)
        {
            return BadRequest(new
            {
                mensaje = "El producto indicado no existe."
            });
        }
        if (producto.IdColors.Count == 0 && dto.IdColor.HasValue || producto.IdColors.Count > 0 && (!dto.IdColor.HasValue || producto.IdColors.All(c => c.IdColor != dto.IdColor.Value)))
            return BadRequest(new { mensaje = "El color seleccionado no corresponde al producto." });

        // Verificar que el usuario exista
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.IdUsuario == dto.IdUsuario);

        if (!usuarioExiste)
        {
            return BadRequest(new
            {
                mensaje = "El usuario indicado no existe."
            });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        foreach (var productId in new[] { movimiento.IdProducto, dto.IdProducto }.Distinct().OrderBy(x => x))
            await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT id_producto FROM producto WHERE id_producto = {productId} FOR UPDATE");

        var oldBucketBalance = await GetBalanceAsync(movimiento.IdProducto, movimiento.IdColor, id);
        if (oldBucketBalance < 0) return BadRequest(new { mensaje = "No se puede modificar: el saldo resultante dejaría existencias negativas en la variante original." });
        var destinationBalance = await GetBalanceAsync(dto.IdProducto, dto.IdColor, id);
        var newEffect = SignedQuantity(dto.TipoMovimiento, dto.CantidadPaquetes, dto.CantidadUnidades, producto.CantidadPresentacion);
        if (destinationBalance + newEffect < 0) return BadRequest(new { mensaje = $"La operación dejaría una existencia negativa ({destinationBalance + newEffect})." });

        movimiento.IdProducto = dto.IdProducto;
        movimiento.IdColor = dto.IdColor;
        movimiento.IdUsuario = dto.IdUsuario;
        movimiento.TipoMovimiento = dto.TipoMovimiento;
        movimiento.CantidadPaquetes = dto.CantidadPaquetes;
        movimiento.CantidadUnidades = dto.CantidadUnidades;
        movimiento.FechaMovimiento = dto.FechaMovimiento;
        movimiento.Observacion = dto.Observacion;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return NoContent();
    }

    // DELETE: api/MovimientoInventarios/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioGestionar)]
    public async Task<IActionResult> DeleteMovimiento(int id)
    {
        var movimiento = await _context.MovimientoInventarios
            .FirstOrDefaultAsync(m => m.IdMovimiento == id);

        if (movimiento == null)
        {
            return NotFound(new
            {
                mensaje = "Movimiento de inventario no encontrado."
            });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.Database.ExecuteSqlInterpolatedAsync($"SELECT id_producto FROM producto WHERE id_producto = {movimiento.IdProducto} FOR UPDATE");
        if (await GetBalanceAsync(movimiento.IdProducto, movimiento.IdColor, id) < 0)
            return BadRequest(new { mensaje = "No se puede eliminar: el saldo resultante dejaría existencias negativas." });
        _context.MovimientoInventarios.Remove(movimiento);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return NoContent();
    }

    private async Task<long> GetBalanceAsync(int productId, int? colorId, int excludeMovementId)
    {
        return await _context.MovimientoInventarios.AsNoTracking()
            .Where(m => m.IdProducto == productId && m.IdColor == colorId && m.IdMovimiento != excludeMovementId)
            .SumAsync(m => (long)(m.TipoMovimiento == "ENTRADA" ? 1 : -1) * ((long)m.CantidadPaquetes * _context.Productos.Where(p => p.IdProducto == productId).Select(p => p.CantidadPresentacion).FirstOrDefault() + m.CantidadUnidades));
    }

    private static long SignedQuantity(string type, int packages, int units, int factor) =>
        (type == "ENTRADA" ? 1L : -1L) * ((long)packages * factor + units);
}
