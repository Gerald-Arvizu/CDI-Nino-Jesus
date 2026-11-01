using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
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
                    NumeroDosis = nv.NumeroDosis,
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
                    nv.IdVacuna == idVacuna && nv.NumeroDosis == 1)
                .Select(nv => new NinoVacunaResponse
                {
                    IdNino = nv.IdNino,
                    IdVacuna = nv.IdVacuna,
                    NumeroDosis = nv.NumeroDosis,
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

        [HttpGet("{idNino}/{idVacuna}/dosis/{numeroDosis:int}")]
        [Authorize(Policy = ApiPermissions.VacunasVer)]
        public async Task<ActionResult<NinoVacunaResponse>> GetDosis(int idNino, int idVacuna, int numeroDosis)
        {
            var item = await _context.NinoVacunas.AsNoTracking().Where(x => x.IdNino == idNino && x.IdVacuna == idVacuna && x.NumeroDosis == numeroDosis)
                .Select(x => new NinoVacunaResponse { IdNino = x.IdNino, IdVacuna = x.IdVacuna, NumeroDosis = x.NumeroDosis, Aplicada = x.Aplicada, FechaAplicacion = x.FechaAplicacion, Observacion = x.Observacion }).FirstOrDefaultAsync();
            return item is null ? NotFound() : Ok(item);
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
                    nv.IdVacuna == request.IdVacuna && nv.NumeroDosis == request.NumeroDosis);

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
                NumeroDosis = request.NumeroDosis,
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
                NumeroDosis = ninoVacuna.NumeroDosis,
                Aplicada = ninoVacuna.Aplicada,
                FechaAplicacion = ninoVacuna.FechaAplicacion,
                Observacion = ninoVacuna.Observacion
            };

            return ninoVacuna.NumeroDosis == 1
                ? CreatedAtAction(nameof(GetNinoVacuna), new { idNino = ninoVacuna.IdNino, idVacuna = ninoVacuna.IdVacuna }, respuesta)
                : CreatedAtAction(nameof(GetDosis), new { idNino = ninoVacuna.IdNino, idVacuna = ninoVacuna.IdVacuna, numeroDosis = ninoVacuna.NumeroDosis }, respuesta);
        }

        // PUT: api/NinoVacunas/1/1
        [HttpPut("{idNino}/{idVacuna}")]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<IActionResult> PutNinoVacuna(
            int idNino,
            int idVacuna,
            NinoVacunaRequest request)
        {
            if (request.NumeroDosis != 1)
                return BadRequest(new { mensaje = "El endpoint histórico sólo modifica la dosis 1; use la ruta específica de dosis." });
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
                    nv.IdVacuna == idVacuna && nv.NumeroDosis == 1);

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

        [HttpPut("{idNino}/{idVacuna}/dosis/{numeroDosis:int}")]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<IActionResult> PutDosis(int idNino, int idVacuna, int numeroDosis, NinoVacunaRequest request)
        {
            if (request.IdNino != idNino || request.IdVacuna != idVacuna || request.NumeroDosis != numeroDosis) return BadRequest(new { mensaje = "Los identificadores de la ruta y del cuerpo deben coincidir." });
            var item = await _context.NinoVacunas.FirstOrDefaultAsync(x => x.IdNino == idNino && x.IdVacuna == idVacuna && x.NumeroDosis == numeroDosis);
            if (item is null) return NotFound();
            item.Aplicada = request.Aplicada; item.FechaAplicacion = request.FechaAplicacion; item.Observacion = request.Observacion;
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

            return Conflict(new { mensaje = "Las dosis forman parte del historial de salud y no se eliminan. Registre la corrección de la dosis mediante edición." });
        }

        [HttpDelete("{idNino}/{idVacuna}/dosis/{numeroDosis:int}")]
        [Authorize(Policy = ApiPermissions.VacunasGestionar)]
        public async Task<IActionResult> DeleteDosis(int idNino, int idVacuna, int numeroDosis)
        {
            var item = await _context.NinoVacunas.FirstOrDefaultAsync(x => x.IdNino == idNino && x.IdVacuna == idVacuna && x.NumeroDosis == numeroDosis);
            if (item is null) return NotFound();
            return Conflict(new { mensaje = "Las dosis forman parte del historial de salud y no se eliminan. Registre la corrección de la dosis mediante edición." });
        }
    }

    // DTO para recibir datos
    public class NinoVacunaRequest
    {
        public int IdNino { get; set; }

        public int IdVacuna { get; set; }

        [Range(1, 100)]
        public int NumeroDosis { get; set; } = 1;

        public bool Aplicada { get; set; }

        public DateOnly? FechaAplicacion { get; set; }

        public string? Observacion { get; set; }
    }

    // DTO para devolver datos
    public class NinoVacunaResponse
    {
        public int IdNino { get; set; }

        public int IdVacuna { get; set; }

        public int NumeroDosis { get; set; } = 1;

        public bool Aplicada { get; set; }

        public DateOnly? FechaAplicacion { get; set; }

        public string? Observacion { get; set; }
    }
}
