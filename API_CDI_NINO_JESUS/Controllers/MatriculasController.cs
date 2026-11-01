using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MatriculasController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public MatriculasController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Matriculas
    [HttpGet]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<Matricula>>> GetMatriculas()
    {
        return await _context.Matriculas
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Matriculas/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<Matricula>> GetMatricula(int id)
    {
        var matricula = await _context.Matriculas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound(new
            {
                mensaje = "Matrícula no encontrada."
            });
        }

        return matricula;
    }

    // POST: api/Matriculas
    [HttpPost]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<Matricula>> PostMatricula(MatriculaDto dto)
    {
        // Verificar que el niño exista
        var ninoExiste = await _context.Ninos
            .AnyAsync(n => n.IdNino == dto.IdNino);

        if (!ninoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El niño indicado no existe."
            });
        }

        var historial = await _context.Matriculas.Where(m => m.IdNino == dto.IdNino).ToListAsync();
        if (historial.Any(m => m.Estado == Matricula.EstadoVigente))
            return Conflict(new { mensaje = "El niño ya tiene una matrícula vigente. Use el registro integral para confirmar explícitamente su cierre." });
        if (historial.Any(m => m.Estado == Matricula.EstadoPorClasificar))
            return Conflict(new { mensaje = "El historial del niño contiene matrículas POR_CLASIFICAR. Resuélvalas desde el asistente antes de continuar." });

        var matricula = new Matricula
        {
            FechaMatricula = dto.FechaMatricula,
            IdNino = dto.IdNino,
            AreaCdi = dto.AreaCdi,
            Nivel = dto.Nivel,
            CuotaMensual = dto.CuotaMensual,
            Observaciones = dto.Observaciones,
            Estado = Matricula.EstadoVigente
        };

        _context.Matriculas.Add(matricula);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo crear la matrícula porque cambió el historial del niño. Recargue y revise su estado actual." });
        }

        return CreatedAtAction(
            nameof(GetMatricula),
            new { id = matricula.IdMatricula },
            matricula
        );
    }

    // PUT: api/Matriculas/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> PutMatricula(
        int id,
        MatriculaDto dto)
    {
        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound(new
            {
                mensaje = "Matrícula no encontrada."
            });
        }

        // Verificar que el niño exista
        var ninoExiste = await _context.Ninos
            .AnyAsync(n => n.IdNino == dto.IdNino);

        if (!ninoExiste)
        {
            return BadRequest(new
            {
                mensaje = "El niño indicado no existe."
            });
        }

        if (matricula.FechaFin.HasValue && dto.FechaMatricula > matricula.FechaFin.Value)
            return BadRequest(new { mensaje = "La fecha de matrícula no puede quedar después de su fecha de cierre." });
        if (matricula.Estado == Matricula.EstadoVigente && matricula.IdNino != dto.IdNino &&
            await _context.Matriculas.AnyAsync(m => m.IdNino == dto.IdNino && m.Estado == Matricula.EstadoVigente && m.IdMatricula != id))
            return Conflict(new { mensaje = "El niño indicado ya tiene una matrícula vigente." });

        matricula.FechaMatricula = dto.FechaMatricula;
        matricula.IdNino = dto.IdNino;
        matricula.AreaCdi = dto.AreaCdi;
        matricula.Nivel = dto.Nivel;
        matricula.CuotaMensual = dto.CuotaMensual;
        matricula.Observaciones = dto.Observaciones;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return StatusCode(500, new
            {
                mensaje = "Ocurrió un error al actualizar la matrícula."
            });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "La actualización incumple una restricción del historial de matrículas." });
        }

        return NoContent();
    }

    // DELETE: api/Matriculas/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> DeleteMatricula(int id)
    {
        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound(new
            {
                mensaje = "Matrícula no encontrada."
            });
        }

        return Conflict(new { mensaje = "Las matrículas forman parte del historial infantil y no se eliminan. Use el flujo de cierre o anulación con confirmación explícita." });
    }
}


// DTO para crear y actualizar matrículas
public class MatriculaDto
{
    public DateOnly FechaMatricula { get; set; }

    public int IdNino { get; set; }

    public string? AreaCdi { get; set; }

    public string? Nivel { get; set; }

    public decimal? CuotaMensual { get; set; }

    public string? Observaciones { get; set; }
}
