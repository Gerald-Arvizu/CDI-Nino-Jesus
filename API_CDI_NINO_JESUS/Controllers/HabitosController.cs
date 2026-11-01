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
public class HabitosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public HabitosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Habitos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.HabitosVer)]
    public async Task<ActionResult<IEnumerable<Habito>>> GetHabitos()
    {
        return await _context.Habitos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Habitos/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.HabitosVer)]
    public async Task<ActionResult<Habito>> GetHabito(int id)
    {
        var habito = await _context.Habitos
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.IdHabito == id);

        if (habito == null)
        {
            return NotFound(new
            {
                mensaje = "Hábito no encontrado."
            });
        }

        return habito;
    }

    // POST: api/Habitos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.HabitosGestionar)]
public async Task<ActionResult<Habito>> PostHabito(HabitoCreateDto dto)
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

    if (await _context.Habitos.AnyAsync(h => h.IdNino == dto.IdNino))
    {
        return Conflict(new { mensaje = "El niño ya tiene un registro de hábitos. Actualice el registro existente." });
    }

    var habito = new Habito
    {
        IdNino = dto.IdNino,
        Apetito = dto.Apetito,
        Sueno = dto.Sueno,
        PreferenciaMusica = dto.PreferenciaMusica,
        SuccionDedo = dto.SuccionDedo,
        UsoChupete = dto.UsoChupete,
        UsaColchon = dto.UsaColchon,
        UsaAlmohada = dto.UsaAlmohada,
        PresentaBerrinches = dto.PresentaBerrinches,
        Comportamiento = dto.Comportamiento,
        TipoJuego = dto.TipoJuego,
        ControlEsfinteres = dto.ControlEsfinteres,
        Miedos = dto.Miedos,
        Observaciones = dto.Observaciones
    };

    _context.Habitos.Add(habito);
    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetHabito),
        new { id = habito.IdHabito },
        habito
    );
}
    // PUT: api/Habitos/1
   [HttpPut("{id}")]
   [Authorize(Policy = ApiPermissions.HabitosGestionar)]
public async Task<IActionResult> PutHabito(
    int id,
    HabitoCreateDto dto)
{
    // Buscar el hábito existente
    var habito = await _context.Habitos
        .FirstOrDefaultAsync(h => h.IdHabito == id);

    if (habito == null)
    {
        return NotFound(new
        {
            mensaje = "Hábito no encontrado."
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

    // Actualizar los datos
    habito.IdNino = dto.IdNino;
    habito.Apetito = dto.Apetito;
    habito.Sueno = dto.Sueno;
    habito.PreferenciaMusica = dto.PreferenciaMusica;
    habito.SuccionDedo = dto.SuccionDedo;
    habito.UsoChupete = dto.UsoChupete;
    habito.UsaColchon = dto.UsaColchon;
    habito.UsaAlmohada = dto.UsaAlmohada;
    habito.PresentaBerrinches = dto.PresentaBerrinches;
    habito.Comportamiento = dto.Comportamiento;
    habito.TipoJuego = dto.TipoJuego;
    habito.ControlEsfinteres = dto.ControlEsfinteres;
    habito.Miedos = dto.Miedos;
    habito.Observaciones = dto.Observaciones;

    await _context.SaveChangesAsync();

    return NoContent();
}

    // DELETE: api/Habitos/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.HabitosGestionar)]
    public async Task<IActionResult> DeleteHabito(int id)
    {
        var habito = await _context.Habitos
            .FirstOrDefaultAsync(h => h.IdHabito == id);

        if (habito == null)
        {
            return NotFound(new
            {
                mensaje = "Hábito no encontrado."
            });
        }

        _context.Habitos.Remove(habito);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
