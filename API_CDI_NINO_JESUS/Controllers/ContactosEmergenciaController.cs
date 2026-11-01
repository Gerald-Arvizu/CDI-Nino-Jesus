using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactosEmergenciaController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ContactosEmergenciaController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/ContactosEmergencia
    [HttpGet]
    [Authorize(Policy = ApiPermissions.ContactosEmergenciaVer)]
    public async Task<ActionResult<IEnumerable<ContactoEmergencium>>> GetContactosEmergencia()
    {
        return await _context.ContactoEmergencia
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/ContactosEmergencia/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.ContactosEmergenciaVer)]
    public async Task<ActionResult<ContactoEmergencium>> GetContactoEmergencia(int id)
    {
        var contacto = await _context.ContactoEmergencia
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdContacto == id);

        if (contacto == null)
        {
            return NotFound(new
            {
                mensaje = "Contacto de emergencia no encontrado."
            });
        }

        return contacto;
    }

    // POST: api/ContactosEmergencia
    [HttpPost]
    [Authorize(Policy = ApiPermissions.ContactosEmergenciaGestionar)]
    public async Task<ActionResult<ContactoEmergencium>> PostContactoEmergencia(
        ContactoEmergencium contacto)
    {
        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == contacto.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        _context.ContactoEmergencia.Add(contacto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetContactoEmergencia),
            new { id = contacto.IdContacto },
            contacto
        );
    }

    // PUT: api/ContactosEmergencia/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.ContactosEmergenciaGestionar)]
    public async Task<IActionResult> PutContactoEmergencia(
        int id,
        ContactoEmergencium contacto)
    {
        if (id != contacto.IdContacto)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID del contacto."
            });
        }

        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == contacto.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        _context.Entry(contacto).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.ContactoEmergencia
                .AnyAsync(c => c.IdContacto == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Contacto de emergencia no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/ContactosEmergencia/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.ContactosEmergenciaGestionar)]
    public async Task<IActionResult> DeleteContactoEmergencia(int id)
    {
        var contacto = await _context.ContactoEmergencia
            .FirstOrDefaultAsync(c => c.IdContacto == id);

        if (contacto == null)
        {
            return NotFound(new
            {
                mensaje = "Contacto de emergencia no encontrado."
            });
        }

        return Conflict(new { mensaje = "El contacto forma parte del expediente de una matrícula y no se elimina. Edite sus datos si requiere una corrección." });
    }
}
