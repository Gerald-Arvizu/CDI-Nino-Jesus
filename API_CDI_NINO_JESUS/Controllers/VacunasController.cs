using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class VacunasController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public VacunasController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Vacunas
    [HttpGet]
    [Authorize(Policy = ApiPermissions.VacunasVer)]
    public async Task<ActionResult<IEnumerable<Vacuna>>> GetVacunas()
    {
        return await _context.Vacunas
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Vacunas/1
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.VacunasVer)]
    public async Task<ActionResult<Vacuna>> GetVacuna(int id)
    {
        var vacuna = await _context.Vacunas
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.IdVacuna == id);

        if (vacuna == null)
        {
            return NotFound(new
            {
                mensaje = "La vacuna no existe."
            });
        }

        return vacuna;
    }

    // POST: api/Vacunas
    [HttpPost]
    [Authorize(Policy = ApiPermissions.VacunasGestionar)]
    public async Task<ActionResult<Vacuna>> PostVacuna(
        VacunaCreateDto dto)
    {
        var vacuna = new Vacuna
        {
            NombreVacuna = dto.NombreVacuna,
            Descripcion = dto.Descripcion
        };

        _context.Vacunas.Add(vacuna);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetVacuna),
            new { id = vacuna.IdVacuna },
            vacuna);
    }

    // PUT: api/Vacunas/1
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.VacunasGestionar)]
    public async Task<IActionResult> PutVacuna(
        int id,
        VacunaCreateDto dto)
    {
        var vacuna = await _context.Vacunas
            .FirstOrDefaultAsync(v => v.IdVacuna == id);

        if (vacuna == null)
        {
            return NotFound(new
            {
                mensaje = "La vacuna no existe."
            });
        }

        vacuna.NombreVacuna = dto.NombreVacuna;
        vacuna.Descripcion = dto.Descripcion;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Vacunas/1
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.VacunasGestionar)]
    public async Task<IActionResult> DeleteVacuna(int id)
    {
        var vacuna = await _context.Vacunas
            .FirstOrDefaultAsync(v => v.IdVacuna == id);

        if (vacuna == null)
        {
            return NotFound(new
            {
                mensaje = "La vacuna no existe."
            });
        }

        _context.Vacunas.Remove(vacuna);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}