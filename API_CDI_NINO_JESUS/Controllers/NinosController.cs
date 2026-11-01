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
public class NinosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public NinosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Ninos
    [HttpGet]
    [Authorize(Policy = ApiPermissions.NinosVer)]
    public async Task<ActionResult<IEnumerable<Nino>>> GetNinos()
    {
        return await _context.Ninos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Ninos/5
    [HttpGet("{id}")]
    [Authorize(Policy = ApiPermissions.NinosVer)]
    public async Task<ActionResult<Nino>> GetNino(int id)
    {
        var nino = await _context.Ninos
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.IdNino == id);

        if (nino == null)
        {
            return NotFound(new
            {
                mensaje = "Niño no encontrado."
            });
        }

        return nino;
    }

    // POST: api/Ninos
    [HttpPost]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<ActionResult<Nino>> PostNino(
        NinoCreateDto dto)
    {
        var nino = new Nino
        {
            NombreNino = dto.NombreNino,
            ApellidoNino = dto.ApellidoNino,
            NombreConocido = dto.NombreConocido,
            LugarNacimiento = dto.LugarNacimiento,
            DepartamentoNacimiento = dto.DepartamentoNacimiento,
            MunicipioNacimiento = dto.MunicipioNacimiento,
            FechaNacimiento = dto.FechaNacimiento,
            Direccion = dto.Direccion,
            TieneHermanos = dto.TieneHermanos,
            HermanosMenores7 = dto.HermanosMenores7,
            HermanosMayores7 = dto.HermanosMayores7,
            Activo = dto.Activo
        };

        _context.Ninos.Add(nino);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetNino),
            new { id = nino.IdNino },
            nino
        );
    }

    // PUT: api/Ninos/5
    [HttpPut("{id}")]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<IActionResult> PutNino(
        int id,
        NinoCreateDto dto)
    {
        var nino = await _context.Ninos
            .FirstOrDefaultAsync(n => n.IdNino == id);

        if (nino == null)
        {
            return NotFound(new
            {
                mensaje = "Niño no encontrado."
            });
        }

        nino.NombreNino = dto.NombreNino;
        nino.ApellidoNino = dto.ApellidoNino;
        nino.NombreConocido = dto.NombreConocido;
        nino.LugarNacimiento = dto.LugarNacimiento;
        nino.DepartamentoNacimiento = dto.DepartamentoNacimiento;
        nino.MunicipioNacimiento = dto.MunicipioNacimiento;
        nino.FechaNacimiento = dto.FechaNacimiento;
        nino.Direccion = dto.Direccion;
        nino.TieneHermanos = dto.TieneHermanos;
        nino.HermanosMenores7 = dto.HermanosMenores7;
        nino.HermanosMayores7 = dto.HermanosMayores7;
        nino.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Ninos/5
    [HttpDelete("{id}")]
    [Authorize(Policy = ApiPermissions.NinosGestionar)]
    public async Task<IActionResult> DeleteNino(int id)
    {
        var nino = await _context.Ninos
            .FirstOrDefaultAsync(n => n.IdNino == id);

        if (nino == null)
        {
            return NotFound(new
            {
                mensaje = "Niño no encontrado."
            });
        }

        var tieneExpediente = await _context.Matriculas.AnyAsync(x => x.IdNino == id)
            || await _context.Saluds.AnyAsync(x => x.IdNino == id)
            || await _context.Habitos.AnyAsync(x => x.IdNino == id)
            || await _context.NinoVacunas.AnyAsync(x => x.IdNino == id)
            || await _context.NinoFamiliars.AnyAsync(x => x.IdNino == id);
        if (tieneExpediente)
            return Conflict(new { mensaje = "El niño tiene información vinculada al expediente. Desactive el registro o gestione sus relaciones; no se elimina el historial infantil." });

        _context.Ninos.Remove(nino);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
