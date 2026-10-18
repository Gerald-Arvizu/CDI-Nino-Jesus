using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResponsablesController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ResponsablesController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Responsables
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Responsable>>> GetResponsables()
    {
        return await _context.Responsables
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Responsables/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Responsable>> GetResponsable(int id)
    {
        var responsable = await _context.Responsables
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdResponsable == id);

        if (responsable == null)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        return responsable;
    }

    // POST: api/Responsables
    [HttpPost]
    public async Task<ActionResult<Responsable>> PostResponsable(Responsable responsable)
    {
        _context.Responsables.Add(responsable);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetResponsable),
            new { id = responsable.IdResponsable },
            responsable
        );
    }

    // PUT: api/Responsables/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutResponsable(
        int id,
        Responsable responsable)
    {
        if (id != responsable.IdResponsable)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID del responsable."
            });
        }

        var responsableExiste = await _context.Responsables
            .AnyAsync(r => r.IdResponsable == id);

        if (!responsableExiste)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        _context.Entry(responsable).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return StatusCode(409, new
            {
                mensaje = "El responsable fue modificado por otro proceso."
            });
        }

        return NoContent();
    }

    // DELETE: api/Responsables/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteResponsable(int id)
    {
        var responsable = await _context.Responsables
            .FindAsync(id);

        if (responsable == null)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        _context.Responsables.Remove(responsable);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}