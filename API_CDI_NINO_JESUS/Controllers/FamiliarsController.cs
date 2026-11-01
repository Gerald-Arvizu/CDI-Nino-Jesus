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
public class FamiliarsController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public FamiliarsController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Familiars
    [HttpGet]
    [Authorize(Policy = ApiPermissions.FamiliaresVer)]
    public async Task<ActionResult<IEnumerable<Familiar>>> GetFamiliars()
    {
        return await _context.Familiars
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Familiars/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.FamiliaresVer)]
    public async Task<ActionResult<Familiar>> GetFamiliar(int id)
    {
        var familiar = await _context.Familiars
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.IdFamiliar == id);

        if (familiar == null)
        {
            return NotFound(new
            {
                mensaje = "Familiar no encontrado."
            });
        }

        return familiar;
    }

    // POST: api/Familiars
    [HttpPost]
    [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
    public async Task<ActionResult<Familiar>> PostFamiliar(
        FamiliarCreateDto dto)
    {
        var familiar = new Familiar
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Edad = dto.Edad,
            Cedula = dto.Cedula,
            Escolaridad = dto.Escolaridad,
            Ocupacion = dto.Ocupacion,
            LugarTrabajo = dto.LugarTrabajo
        };

        _context.Familiars.Add(familiar);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetFamiliar),
            new { id = familiar.IdFamiliar },
            familiar
        );
    }

    // PUT: api/Familiars/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> PutFamiliar(
        int id,
        FamiliarCreateDto dto)
    {
        var familiar = await _context.Familiars
            .FirstOrDefaultAsync(f => f.IdFamiliar == id);

        if (familiar == null)
        {
            return NotFound(new
            {
                mensaje = "Familiar no encontrado."
            });
        }

        familiar.Nombre = dto.Nombre;
        familiar.Apellido = dto.Apellido;
        familiar.Edad = dto.Edad;
        familiar.Cedula = dto.Cedula;
        familiar.Escolaridad = dto.Escolaridad;
        familiar.Ocupacion = dto.Ocupacion;
        familiar.LugarTrabajo = dto.LugarTrabajo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Familiars/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
    public async Task<IActionResult> DeleteFamiliar(int id)
    {
        var familiar = await _context.Familiars
            .FirstOrDefaultAsync(f => f.IdFamiliar == id);

        if (familiar == null)
        {
            return NotFound(new
            {
                mensaje = "Familiar no encontrado."
            });
        }

        if (await _context.NinoFamiliars.AnyAsync(x => x.IdFamiliar == id))
            return Conflict(new { mensaje = "El familiar conserva vínculos con expedientes infantiles. Quite los vínculos explícitamente antes de eliminar su perfil." });

        _context.Familiars.Remove(familiar);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
