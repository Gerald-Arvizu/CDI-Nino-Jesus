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
public class ResponsablesController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public ResponsablesController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Responsables
    [HttpGet]
    [Authorize(Policy = ApiPermissions.ResponsablesVer)]
    public async Task<ActionResult<IEnumerable<Responsable>>> GetResponsables()
    {
        return await _context.Responsables
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Responsables/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.ResponsablesVer)]
    public async Task<ActionResult<Responsable>> GetResponsable(int id)
    {
        var responsable = await _context.Responsables
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdResponsable == id);

        if (responsable == null)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        return responsable;
    }

    // POST: api/Responsables
    [HttpPost]
    [Authorize(Policy = ApiPermissions.ResponsablesGestionar)]
    public async Task<ActionResult<Responsable>> PostResponsable(
        ResponsableCreateDto dto)
    {
        var responsable = new Responsable
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Edad = dto.Edad,
            Cedula = dto.Cedula,
            Ocupacion = dto.Ocupacion,
            Escolaridad = dto.Escolaridad,
            DireccionActual = dto.DireccionActual,
            TelefonoCasa = dto.TelefonoCasa,
            Celular = dto.Celular,
            LugarTrabajo = dto.LugarTrabajo,
            TelefonoTrabajo = dto.TelefonoTrabajo,
            HorarioTrabajo = dto.HorarioTrabajo,
            Salario = dto.Salario,
            EstadoCivil = dto.EstadoCivil
        };

        _context.Responsables.Add(responsable);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetResponsable),
            new { id = responsable.IdResponsable },
            responsable
        );
    }

    // PUT: api/Responsables/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> PutResponsable(
        int id,
        ResponsableCreateDto dto)
    {
        var responsable = await _context.Responsables
            .FirstOrDefaultAsync(r => r.IdResponsable == id);

        if (responsable == null)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        responsable.Nombre = dto.Nombre;
        responsable.Apellido = dto.Apellido;
        responsable.Edad = dto.Edad;
        responsable.Cedula = dto.Cedula;
        responsable.Ocupacion = dto.Ocupacion;
        responsable.Escolaridad = dto.Escolaridad;
        responsable.DireccionActual = dto.DireccionActual;
        responsable.TelefonoCasa = dto.TelefonoCasa;
        responsable.Celular = dto.Celular;
        responsable.LugarTrabajo = dto.LugarTrabajo;
        responsable.TelefonoTrabajo = dto.TelefonoTrabajo;
        responsable.HorarioTrabajo = dto.HorarioTrabajo;
        responsable.Salario = dto.Salario;
        responsable.EstadoCivil = dto.EstadoCivil;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Responsables/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.ResponsablesGestionar)]
    public async Task<IActionResult> DeleteResponsable(int id)
    {
        var responsable = await _context.Responsables
            .FirstOrDefaultAsync(r => r.IdResponsable == id);

        if (responsable == null)
        {
            return NotFound(new
            {
                mensaje = "Responsable no encontrado."
            });
        }

        if (await _context.MatriculaResponsables.AnyAsync(x => x.IdResponsable == id))
            return Conflict(new { mensaje = "El responsable conserva vínculos con matrículas. Desasócielo según el proceso vigente antes de eliminar su perfil." });

        _context.Responsables.Remove(responsable);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
