using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public RolesController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Roles
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
    {
        return await _context.Roles
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Roles/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Rol>> GetRol(int id)
    {
        var rol = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRol == id);

        if (rol == null)
        {
            return NotFound(new
            {
                mensaje = "Rol no encontrado."
            });
        }

        return rol;
    }

    // POST: api/Roles
    [HttpPost]
    public async Task<ActionResult<Rol>> PostRol(Rol rol)
    {
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetRol),
            new { id = rol.IdRol },
            rol
        );
    }

    // PUT: api/Roles/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRol(
        int id,
        Rol rol)
    {
        if (id != rol.IdRol)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID enviado."
            });
        }

        _context.Entry(rol).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Roles
                .AnyAsync(r => r.IdRol == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Rol no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/Roles/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRol(int id)
    {
        var rol = await _context.Roles
            .FirstOrDefaultAsync(r => r.IdRol == id);

        if (rol == null)
        {
            return NotFound(new
            {
                mensaje = "Rol no encontrado."
            });
        }

        _context.Roles.Remove(rol);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}