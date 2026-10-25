using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MatriculaResponsablesController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public MatriculaResponsablesController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/MatriculaResponsables
    [HttpGet]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<MatriculaResponsable>>> GetMatriculaResponsables()
    {
        return await _context.MatriculaResponsables
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/MatriculaResponsables/1/1
    [HttpGet("{idMatricula}/{idResponsable}")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<MatriculaResponsable>> GetMatriculaResponsable(
        int idMatricula,
        int idResponsable)
    {
        var matriculaResponsable = await _context.MatriculaResponsables
            .AsNoTracking()
            .FirstOrDefaultAsync(mr =>
                mr.IdMatricula == idMatricula &&
                mr.IdResponsable == idResponsable);

        if (matriculaResponsable == null)
        {
            return NotFound(new
            {
                mensaje = "La relación entre matrícula y responsable no fue encontrada."
            });
        }

        return matriculaResponsable;
    }

    // POST: api/MatriculaResponsables
    [HttpPost]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<MatriculaResponsable>> PostMatriculaResponsable(
        MatriculaResponsableDto dto)
    {
        // Verificar que la matrícula exista
        var matriculaExiste = await _context.Matriculas
            .AnyAsync(m => m.IdMatricula == dto.IdMatricula);

        if (!matriculaExiste)
        {
            return BadRequest(new
            {
                mensaje = "La matrícula indicada no existe."
            });
        }

        // Verificar que el responsable exista
        var responsableExiste = await _context.Responsables
            .AnyAsync(r => r.IdResponsable == dto.IdResponsable);

        if (!responsableExiste)
        {
            return BadRequest(new
            {
                mensaje = "El responsable indicado no existe."
            });
        }

        // Verificar si ya existe la relación
        var relacionExiste = await _context.MatriculaResponsables
            .AnyAsync(mr =>
                mr.IdMatricula == dto.IdMatricula &&
                mr.IdResponsable == dto.IdResponsable);

        if (relacionExiste)
        {
            return Conflict(new
            {
                mensaje = "La relación entre esta matrícula y este responsable ya existe."
            });
        }

        // Crear la entidad
        var matriculaResponsable = new MatriculaResponsable
        {
            IdMatricula = dto.IdMatricula,
            IdResponsable = dto.IdResponsable,
            Parentesco = dto.Parentesco
        };

        _context.MatriculaResponsables.Add(matriculaResponsable);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetMatriculaResponsable),
            new
            {
                idMatricula = matriculaResponsable.IdMatricula,
                idResponsable = matriculaResponsable.IdResponsable
            },
            matriculaResponsable
        );
    }

    // PUT: api/MatriculaResponsables/1/1
    [HttpPut("{idMatricula}/{idResponsable}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> PutMatriculaResponsable(
        int idMatricula,
        int idResponsable,
        MatriculaResponsableDto dto)
    {
        if (idMatricula != dto.IdMatricula ||
            idResponsable != dto.IdResponsable)
        {
            return BadRequest(new
            {
                mensaje = "Los IDs de la URL no coinciden con los IDs enviados."
            });
        }

        var matriculaResponsable = await _context.MatriculaResponsables
            .FirstOrDefaultAsync(mr =>
                mr.IdMatricula == idMatricula &&
                mr.IdResponsable == idResponsable);

        if (matriculaResponsable == null)
        {
            return NotFound(new
            {
                mensaje = "La relación entre matrícula y responsable no fue encontrada."
            });
        }

        matriculaResponsable.Parentesco = dto.Parentesco;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/MatriculaResponsables/1/1
    [HttpDelete("{idMatricula}/{idResponsable}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> DeleteMatriculaResponsable(
        int idMatricula,
        int idResponsable)
    {
        var matriculaResponsable = await _context.MatriculaResponsables
            .FirstOrDefaultAsync(mr =>
                mr.IdMatricula == idMatricula &&
                mr.IdResponsable == idResponsable);

        if (matriculaResponsable == null)
        {
            return NotFound(new
            {
                mensaje = "La relación entre matrícula y responsable no fue encontrada."
            });
        }

        _context.MatriculaResponsables.Remove(matriculaResponsable);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}