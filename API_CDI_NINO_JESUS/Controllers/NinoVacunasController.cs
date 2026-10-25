using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NinoVacunasController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public NinoVacunasController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/NinoVacunas
        [HttpGet]
        [Authorize(Policy = ApiPermissions.VacunasVer)]
        public async Task<ActionResult<IEnumerable<NinoVacunaResponse>>> GetNinoVacunas()
        {
            var vacunas = await _context.NinoVacunas
                .Select(nv => new NinoVacunaResponse
                {
                    IdNino = nv.IdNino,
                    IdVacuna = nv.IdVacuna,
                    Aplicada = nv.Aplicada,
                    FechaAplicacion = nv.FechaAplicacion,
                    Observacion = nv.Observacion
                })
                .ToListAsync();

            return Ok(vacunas);
        }

        // GET: api/NinoVacunas/1/1
        [HttpGet("{idNino}/{idVacuna}")]
        [Authorize(Policy = ApiPermissions.VacunasVer)]
        public async Task<ActionResult<NinoVacunaResponse>> GetNinoVacuna(
            int idNino,
            int idVacuna)
        {
            var vacuna = await _context.NinoVacunas
                .Where(nv =>
                    nv.IdNino == idNino &&
                    nv.IdVacuna == idVacuna)
                .Select(nv => new NinoVacunaResponse
                {
                    IdNino = nv.IdNino,
                    IdVacuna = nv.IdVacuna,
                    Aplicada = nv.Aplicada,
                    FechaAplicacion = nv.FechaAplicacion,
                    Observacion = nv.Observacion
                })
                .FirstOrDefaultAsync();

            if (vacuna == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de vacuna del niño no existe."
                });
            }

            return Ok(vacuna);
        }

        // POST: api/NinoVacunas
        [HttpPost]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<ActionResult<NinoVacunaResponse>> PostNinoVacuna(
            NinoVacunaRequest request)
        {
            // Verificar que exista el niño
            var ninoExiste = await _context.Ninos
                .AnyAsync(n => n.IdNino == request.IdNino);

            if (!ninoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El niño indicado no existe."
                });
            }

            // Verificar que exista la vacuna
            var vacunaExiste = await _context.Vacunas
                .AnyAsync(v => v.IdVacuna == request.IdVacuna);

            if (!vacunaExiste)
            {
                return BadRequest(new
                {
                    mensaje = "La vacuna indicada no existe."
                });
            }

            // Verificar si ya existe la relación
            var registroExiste = await _context.NinoVacunas
                .AnyAsync(nv =>
                    nv.IdNino == request.IdNino &&
                    nv.IdVacuna == request.IdVacuna);

            if (registroExiste)
            {
                return BadRequest(new
                {
                    mensaje = "Este registro de vacuna para el niño ya existe."
                });
            }

            var ninoVacuna = new NinoVacuna
            {
                IdNino = request.IdNino,
                IdVacuna = request.IdVacuna,
                Aplicada = request.Aplicada,
                FechaAplicacion = request.FechaAplicacion,
                Observacion = request.Observacion
            };

            _context.NinoVacunas.Add(ninoVacuna);

            await _context.SaveChangesAsync();

            var respuesta = new NinoVacunaResponse
            {
                IdNino = ninoVacuna.IdNino,
                IdVacuna = ninoVacuna.IdVacuna,
                Aplicada = ninoVacuna.Aplicada,
                FechaAplicacion = ninoVacuna.FechaAplicacion,
                Observacion = ninoVacuna.Observacion
            };

            return CreatedAtAction(
                nameof(GetNinoVacuna),
                new
                {
                    idNino = ninoVacuna.IdNino,
                    idVacuna = ninoVacuna.IdVacuna
                },
                respuesta);
        }

        // PUT: api/NinoVacunas/1/1
        [HttpPut("{idNino}/{idVacuna}")]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<IActionResult> PutNinoVacuna(
            int idNino,
            int idVacuna,
            NinoVacunaRequest request)
        {
            if (idNino != request.IdNino ||
                idVacuna != request.IdVacuna)
            {
                return BadRequest(new
                {
                    mensaje = "Los IDs de la URL no coinciden con los datos enviados."
                });
            }

            var ninoVacuna = await _context.NinoVacunas
                .FirstOrDefaultAsync(nv =>
                    nv.IdNino == idNino &&
                    nv.IdVacuna == idVacuna);

            if (ninoVacuna == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de vacuna del niño no existe."
                });
            }

            ninoVacuna.Aplicada = request.Aplicada;
            ninoVacuna.FechaAplicacion = request.FechaAplicacion;
            ninoVacuna.Observacion = request.Observacion;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/NinoVacunas/1/1
        [HttpDelete("{idNino}/{idVacuna}")]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<IActionResult> DeleteNinoVacuna(
            int idNino,
            int idVacuna)
        {
            var ninoVacuna = await _context.NinoVacunas
                .FirstOrDefaultAsync(nv =>
                    nv.IdNino == idNino &&
                    nv.IdVacuna == idVacuna);

            if (ninoVacuna == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de vacuna del niño no existe."
                });
            }

            _context.NinoVacunas.Remove(ninoVacuna);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // DTO para recibir datos
    public class NinoVacunaRequest
    {
        public int IdNino { get; set; }

        public int IdVacuna { get; set; }

        public bool Aplicada { get; set; }

        public DateOnly? FechaAplicacion { get; set; }

        public string? Observacion { get; set; }
    }

    // DTO para devolver datos
    public class NinoVacunaResponse
    {
        public int IdNino { get; set; }

        public int IdVacuna { get; set; }

        public bool Aplicada { get; set; }

        public DateOnly? FechaAplicacion { get; set; }

        public string? Observacion { get; set; }
    }
}