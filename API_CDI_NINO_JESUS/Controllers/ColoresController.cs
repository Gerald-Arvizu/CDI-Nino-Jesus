using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ColoresController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ColoresController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Colores
    [HttpGet]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<IEnumerable<Color>>> GetColores()
    {
        return await _context.Colors
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Colores/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosVer)]
    public async Task<ActionResult<Color>> GetColor(int id)
    {
        var color = await _context.Colors
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdColor == id);

        if (color == null)
        {
            return NotFound(new
            {
                mensaje = "Color no encontrado."
            });
        }

        return color;
    }

    // POST: api/Colores
    [HttpPost]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<ActionResult<Color>> PostColor(Color color)
    {
        _context.Colors.Add(color);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetColor),
            new { id = color.IdColor },
            color
        );
    }

    // PUT: api/Colores/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> PutColor(int id, Color color)
    {
        if (id != color.IdColor)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID enviado."
            });
        }

        _context.Entry(color).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Colors
                .AnyAsync(c => c.IdColor == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Color no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/Colores/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.ProductosGestionar)]
    public async Task<IActionResult> DeleteColor(int id)
    {
        var color = await _context.Colors
            .FirstOrDefaultAsync(c => c.IdColor == id);

        if (color == null)
        {
            return NotFound(new
            {
                mensaje = "Color no encontrado."
            });
        }

        _context.Colors.Remove(color);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}