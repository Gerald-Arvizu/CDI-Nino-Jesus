using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public DocumentosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Documentos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.DocumentosVer)]
    public async Task<ActionResult<IEnumerable<Documento>>> GetDocumentos()
    {
        return await _context.Documentos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Documentos/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.DocumentosVer)]
    public async Task<ActionResult<Documento>> GetDocumento(int id)
    {
        var documento = await _context.Documentos
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.IdDocumento == id);

        if (documento == null)
        {
            return NotFound(new
            {
                mensaje = "Documento no encontrado."
            });
        }

        return documento;
    }

    // POST: api/Documentos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.DocumentosGestionar)]
    public async Task<ActionResult<Documento>> PostDocumento(Documento documento)
    {
        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == documento.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        // Verificar que el tipo de documento exista
        var tipoDocumentoExiste = await _context.TipoDocumentos
            .AnyAsync(t => t.IdTipoDocumento == documento.IdTipoDocumento);

        if (!tipoDocumentoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El tipo de documento indicado no existe."
            });
        }

        if (await _context.Documentos.AnyAsync(d => d.IdMatricula == documento.IdMatricula && d.IdTipoDocumento == documento.IdTipoDocumento))
            return Conflict(new { mensaje = "Este tipo de documento ya está registrado para la matrícula. Edite el registro existente." });

        _context.Documentos.Add(documento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetDocumento),
            new { id = documento.IdDocumento },
            documento
        );
    }

    // PUT: api/Documentos/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.DocumentosGestionar)]
    public async Task<IActionResult> PutDocumento(
        int id,
        Documento documento)
    {
        if (id != documento.IdDocumento)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID del documento."
            });
        }

        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == documento.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        // Verificar que el tipo de documento exista
        var tipoDocumentoExiste = await _context.TipoDocumentos
            .AnyAsync(t => t.IdTipoDocumento == documento.IdTipoDocumento);

        if (!tipoDocumentoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El tipo de documento indicado no existe."
            });
        }

        _context.Entry(documento).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var existe = await _context.Documentos
                .AnyAsync(d => d.IdDocumento == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Documento no encontrado."
                });
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/Documentos/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.DocumentosGestionar)]
    public async Task<IActionResult> DeleteDocumento(int id)
    {
        var documento = await _context.Documentos
            .FirstOrDefaultAsync(d => d.IdDocumento == id);

        if (documento == null)
        {
            return NotFound(new
            {
                mensaje = "Documento no encontrado."
            });
        }

        return Conflict(new { mensaje = "Los documentos pertenecen al historial de matrícula y no se eliminan. Corrija su estado mediante edición." });
    }
}
