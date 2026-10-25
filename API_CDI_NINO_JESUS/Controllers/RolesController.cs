using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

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
    [Authorize(Policy = ApiPermissions.RolesVer)]
    public async Task<ActionResult<IEnumerable<object>>> GetRoles()
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .Include(r => r.IdPermisos)
            .Select(r => new
            {
                r.IdRol,
                r.NombreRol,
                r.Descripcion,
                IdPermisos = r.IdPermisos
                    .Select(p => p.IdPermiso)
                    .ToList()
            })
            .ToListAsync();

        return Ok(roles);
    }

    // GET: api/Roles/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.RolesVer)]
    public async Task<ActionResult<object>> GetRol(int id)
    {
        var rol = await _context.Roles
            .AsNoTracking()
            .Include(r => r.IdPermisos)
            .Where(r => r.IdRol == id)
            .Select(r => new
            {
                r.IdRol,
                r.NombreRol,
                r.Descripcion,
                IdPermisos = r.IdPermisos
                    .Select(p => p.IdPermiso)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (rol == null)
        {
            return NotFound(new
            {
                mensaje = "Rol no encontrado."
            });
        }

        return Ok(rol);
    }

    // POST: api/Roles
    [HttpPost]
    [Authorize(Policy = ApiPermissions.RolesGestionar)]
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
    [Authorize(Policy = ApiPermissions.RolesGestionar)]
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

        var rolExiste = await _context.Roles
            .AnyAsync(r => r.IdRol == id);

        if (!rolExiste)
        {
            return NotFound(new
            {
                mensaje = "Rol no encontrado."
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

    // POST: api/Roles/1/permisos/1
    [HttpPost("{idRol}/permisos/{idPermiso}")]
    [Authorize(Policy = ApiPermissions.RolesGestionar)]
    public async Task<IActionResult> AsignarPermiso(
        int idRol,
        int idPermiso)
    {
        // Buscar el rol junto con sus permisos
        var rol = await _context.Roles
            .Include(r => r.IdPermisos)
            .FirstOrDefaultAsync(r => r.IdRol == idRol);

        if (rol == null)
        {
            return NotFound(new
            {
                mensaje = "Rol no encontrado."
            });
        }

        // Buscar el permiso
        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(p => p.IdPermiso == idPermiso);

        if (permiso == null)
        {
            return NotFound(new
            {
                mensaje = "Permiso no encontrado."
            });
        }

        // Verificar si el permiso ya está asignado
        if (rol.IdPermisos.Any(p => p.IdPermiso == idPermiso))
        {
            return Conflict(new
            {
                mensaje = "El permiso ya está asignado a este rol."
            });
        }

        // Asignar permiso al rol
        rol.IdPermisos.Add(permiso);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Roles/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.RolesGestionar)]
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