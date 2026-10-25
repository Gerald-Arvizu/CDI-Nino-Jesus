using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CasasController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public CasasController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Casas
    [HttpGet]
    [Authorize(Policy = ApiPermissions.NinosVer)]
    public async Task<ActionResult<IEnumerable<Casa>>> GetCasas()
    {
        return await _context.Casas
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Casas/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.NinosVer)]
    public async Task<ActionResult<Casa>> GetCasa(int id)
    {
        var casa = await _context.Casas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCasa == id);

        if (casa == null)
        {
            return NotFound(new
            {
                mensaje = "Casa no encontrada."
            });
        }

        return casa;
    }

    // POST: api/Casas
    [HttpPost]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<ActionResult<Casa>> PostCasa(Casa casa)
    {
        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == casa.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        _context.Casas.Add(casa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCasa),
            new { id = casa.IdCasa },
            casa
        );
    }

    // PUT: api/Casas/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<IActionResult> PutCasa(int id, Casa casa)
    {
        if (id != casa.IdCasa)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID de la casa."
            });
        }

        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == casa.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        _context.Entry(casa).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Casas
                .AnyAsync(c => c.IdCasa == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Casa no encontrada."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/Casas/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<IActionResult> DeleteCasa(int id)
    {
        var casa = await _context.Casas
            .FirstOrDefaultAsync(c => c.IdCasa == id);

        if (casa == null)
        {
            return NotFound(new
            {
                mensaje = "Casa no encontrada."
            });
        }

        _context.Casas.Remove(casa);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}