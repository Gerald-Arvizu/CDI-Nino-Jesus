using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FamiliarsController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public FamiliarsController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Familiars
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Familiar>>> GetFamiliars()
    {
        return await _context.Familiars
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Familiars/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Familiar>> GetFamiliar(int id)
    {
        var familiar = await _context.Familiars
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.IdFamiliar == id);

        if (familiar == null)
        {
            return NotFound(new
            {
                mensaje = "Familiar no encontrado."
            });
        }

        return familiar;
    }

    // POST: api/Familiars
    [HttpPost]
    public async Task<ActionResult<Familiar>> PostFamiliar(Familiar familiar)
    {
        _context.Familiars.Add(familiar);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetFamiliar),
            new { id = familiar.IdFamiliar },
            familiar
        );
    }

    // PUT: api/Familiars/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFamiliar(
        int id,
        Familiar familiar)
    {
        if (id != familiar.IdFamiliar)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID enviado."
            });
        }

        _context.Entry(familiar).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Familiars
                .AnyAsync(f => f.IdFamiliar == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Familiar no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/Familiars/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFamiliar(int id)
    {
        var familiar = await _context.Familiars
            .FirstOrDefaultAsync(f => f.IdFamiliar == id);

        if (familiar == null)
        {
            return NotFound(new
            {
                mensaje = "Familiar no encontrado."
            });
        }

        _context.Familiars.Remove(familiar);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}