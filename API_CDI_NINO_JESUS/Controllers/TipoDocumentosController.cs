using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TipoDocumentosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public TipoDocumentosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/TipoDocumentos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.TiposDocumentoVer)]
    public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTipoDocumentos()
    {
        return await _context.TipoDocumentos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/TipoDocumentos/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.TiposDocumentoVer)]
    public async Task<ActionResult<TipoDocumento>> GetTipoDocumento(int id)
    {
        var tipoDocumento = await _context.TipoDocumentos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdTipoDocumento == id);

        if (tipoDocumento == null)
        {
            return NotFound(new
            {
                mensaje = "Tipo de documento no encontrado."
            });
        }

        return tipoDocumento;
    }

    // POST: api/TipoDocumentos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.TiposDocumentoGestionar)]
    public async Task<ActionResult<TipoDocumento>> PostTipoDocumento(
        TipoDocumento tipoDocumento)
    {
        _context.TipoDocumentos.Add(tipoDocumento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTipoDocumento),
            new { id = tipoDocumento.IdTipoDocumento },
            tipoDocumento
        );
    }

    // PUT: api/TipoDocumentos/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> PutTipoDocumento(
        int id,
        TipoDocumento tipoDocumento)
    {
        if (id != tipoDocumento.IdTipoDocumento)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID del tipo de documento."
            });
        }

        _context.Entry(tipoDocumento).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.TipoDocumentos
                .AnyAsync(t => t.IdTipoDocumento == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Tipo de documento no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/TipoDocumentos/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.TiposDocumentoGestionar)]
    public async Task<IActionResult> DeleteTipoDocumento(int id)
    {
        var tipoDocumento = await _context.TipoDocumentos
            .FirstOrDefaultAsync(t => t.IdTipoDocumento == id);

        if (tipoDocumento == null)
        {
            return NotFound(new
            {
                mensaje = "Tipo de documento no encontrado."
            });
        }

        if (await _context.Documentos.AnyAsync(x => x.IdTipoDocumento == id))
            return Conflict(new { mensaje = "Este tipo documental está asociado a documentos del historial. No puede eliminarse mientras conserve registros." });

        _context.TipoDocumentos.Remove(tipoDocumento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
