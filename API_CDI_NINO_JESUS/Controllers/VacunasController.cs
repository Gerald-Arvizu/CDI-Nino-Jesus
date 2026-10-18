using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VacunasController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public VacunasController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/Vacunas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vacuna>>> GetVacunas()
        {
            return await _context.Vacunas.ToListAsync();
        }

        // GET: api/Vacunas/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Vacuna>> GetVacuna(int id)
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

            return vacuna;
        }

        // POST: api/Vacunas
        [HttpPost]
        public async Task<ActionResult<Vacuna>> PostVacuna(Vacuna vacuna)
        {
            _context.Vacunas.Add(vacuna);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetVacuna),
                new { id = vacuna.IdVacuna },
                vacuna);
        }

        // PUT: api/Vacunas/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVacuna(
            int id,
            Vacuna vacuna)
        {
            if (id != vacuna.IdVacuna)
            {
                return BadRequest(new
                {
                    mensaje = "El ID de la URL no coincide con el ID de la vacuna."
                });
            }

            var existe = await _context.Vacunas
                .AnyAsync(v => v.IdVacuna == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "La vacuna no existe."
                });
            }

            _context.Entry(vacuna).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Vacunas/1
        [HttpDelete("{id}")]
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
}