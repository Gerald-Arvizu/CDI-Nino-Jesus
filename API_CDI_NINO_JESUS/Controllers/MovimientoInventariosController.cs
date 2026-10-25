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
    public async Task<ActionResult<IEnumerable<MovimientoInventario>>> GetMovimientos()
    {
        return await _context.MovimientoInventarios
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/MovimientoInventarios/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.MovimientosInventarioVer)]
    public async Task<ActionResult<MovimientoInventario>> GetMovimiento(int id)
    {
        var movimiento = await _context.MovimientoInventarios
            .AsNoTracking()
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
        // Verificar que el producto exista
        var productoExiste = await _context.Productos
            .AnyAsync(p => p.IdProducto == dto.IdProducto);

        if (!productoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El producto indicado no existe."
            });
        }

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

        var movimiento = new MovimientoInventario
        {
            IdProducto = dto.IdProducto,
            IdUsuario = dto.IdUsuario,
            TipoMovimiento = dto.TipoMovimiento,
            CantidadPaquetes = dto.CantidadPaquetes,
            CantidadUnidades = dto.CantidadUnidades,
            FechaMovimiento = dto.FechaMovimiento,
            Observacion = dto.Observacion
        };

        _context.MovimientoInventarios.Add(movimiento);
        await _context.SaveChangesAsync();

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
        var movimiento = await _context.MovimientoInventarios
            .FirstOrDefaultAsync(m => m.IdMovimiento == id);

        if (movimiento == null)
        {
            return NotFound(new
            {
                mensaje = "Movimiento de inventario no encontrado."
            });
        }

        // Verificar que el producto exista
        var productoExiste = await _context.Productos
            .AnyAsync(p => p.IdProducto == dto.IdProducto);

        if (!productoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El producto indicado no existe."
            });
        }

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

        movimiento.IdProducto = dto.IdProducto;
        movimiento.IdUsuario = dto.IdUsuario;
        movimiento.TipoMovimiento = dto.TipoMovimiento;
        movimiento.CantidadPaquetes = dto.CantidadPaquetes;
        movimiento.CantidadUnidades = dto.CantidadUnidades;
        movimiento.FechaMovimiento = dto.FechaMovimiento;
        movimiento.Observacion = dto.Observacion;

        await _context.SaveChangesAsync();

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

        _context.MovimientoInventarios.Remove(movimiento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}