using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NinosController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;

    public NinosController(CdiNinoJesusContext context)
    {
        _context = context;
    }

    // GET: api/Ninos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Nino>>> GetNinos()
    {
        return await _context.Ninos
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/Ninos/5
    [HttpGet("{id}")]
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
    public async Task<ActionResult<Nino>> PostNino(Nino nino)
    {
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
    public async Task<IActionResult> PutNino(int id, Nino nino)
    {
        if (id != nino.IdNino)
        {
            return BadRequest(new
            {
                mensaje = "El ID de la URL no coincide con el ID del niño."
            });
        }

        var ninoExistente = await _context.Ninos
            .FirstOrDefaultAsync(n => n.IdNino == id);

        if (ninoExistente == null)
        {
            return NotFound(new
            {
                mensaje = "Niño no encontrado."
            });
        }

        ninoExistente.NombreNino = nino.NombreNino;
        ninoExistente.ApellidoNino = nino.ApellidoNino;
        ninoExistente.NombreConocido = nino.NombreConocido;
        ninoExistente.LugarNacimiento = nino.LugarNacimiento;
        ninoExistente.DepartamentoNacimiento = nino.DepartamentoNacimiento;
        ninoExistente.MunicipioNacimiento = nino.MunicipioNacimiento;
        ninoExistente.FechaNacimiento = nino.FechaNacimiento;
        ninoExistente.Direccion = nino.Direccion;
        ninoExistente.TieneHermanos = nino.TieneHermanos;
        ninoExistente.HermanosMenores7 = nino.HermanosMenores7;
        ninoExistente.HermanosMayores7 = nino.HermanosMayores7;
        ninoExistente.Activo = nino.Activo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Ninos/5
    [HttpDelete("{id}")]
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

        _context.Ninos.Remove(nino);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}