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
    public class SaludsController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public SaludsController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/Saluds
        [HttpGet]
        [Authorize(Policy = ApiPermissions.SaludVer)]
        public async Task<ActionResult<IEnumerable<SaludResponse>>> GetSaluds()
        {
            var saluds = await _context.Saluds
                .Select(s => new SaludResponse
                {
                    IdSalud = s.IdSalud,
                    IdNino = s.IdNino,
                    NacimientoTermino = s.NacimientoTermino,
                    TipoParto = s.TipoParto,
                    LloroAlNacer = s.LloroAlNacer,
                    Enfermedades = s.Enfermedades,
                    Alergias = s.Alergias,
                    TipoAlergia = s.TipoAlergia,
                    Discapacidad = s.Discapacidad,
                    TipoDiscapacidad = s.TipoDiscapacidad,
                    CuidadosEnfermedad = s.CuidadosEnfermedad,
                    Observaciones = s.Observaciones
                })
                .ToListAsync();

            return Ok(saluds);
        }

        // GET: api/Saluds/1
        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.SaludVer)]
        public async Task<ActionResult<SaludResponse>> GetSalud(int id)
        {
            var salud = await _context.Saluds
                .Where(s => s.IdSalud == id)
                .Select(s => new SaludResponse
                {
                    IdSalud = s.IdSalud,
                    IdNino = s.IdNino,
                    NacimientoTermino = s.NacimientoTermino,
                    TipoParto = s.TipoParto,
                    LloroAlNacer = s.LloroAlNacer,
                    Enfermedades = s.Enfermedades,
                    Alergias = s.Alergias,
                    TipoAlergia = s.TipoAlergia,
                    Discapacidad = s.Discapacidad,
                    TipoDiscapacidad = s.TipoDiscapacidad,
                    CuidadosEnfermedad = s.CuidadosEnfermedad,
                    Observaciones = s.Observaciones
                })
                .FirstOrDefaultAsync();

            if (salud == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de salud no existe."
                });
            }

            return Ok(salud);
        }

        // POST: api/Saluds
        [HttpPost]
        [Authorize(Policy = ApiPermissions.SaludGestionar)]
        public async Task<ActionResult<SaludResponse>> PostSalud(
            SaludRequest request)
        {
            var ninoExiste = await _context.Ninos
                .AnyAsync(n => n.IdNino == request.IdNino);

            if (!ninoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El niño indicado no existe."
                });
            }

            if (await _context.Saluds.AnyAsync(s => s.IdNino == request.IdNino))
                return Conflict(new { mensaje = "El niño ya tiene un expediente de salud. Actualice el registro existente." });

            var salud = new Salud
            {
                IdNino = request.IdNino,
                NacimientoTermino = request.NacimientoTermino,
                TipoParto = request.TipoParto,
                LloroAlNacer = request.LloroAlNacer,
                Enfermedades = request.Enfermedades,
                Alergias = request.Alergias,
                TipoAlergia = request.TipoAlergia,
                Discapacidad = request.Discapacidad,
                TipoDiscapacidad = request.TipoDiscapacidad,
                CuidadosEnfermedad = request.CuidadosEnfermedad,
                Observaciones = request.Observaciones
            };

            _context.Saluds.Add(salud);

            await _context.SaveChangesAsync();

            var respuesta = new SaludResponse
            {
                IdSalud = salud.IdSalud,
                IdNino = salud.IdNino,
                NacimientoTermino = salud.NacimientoTermino,
                TipoParto = salud.TipoParto,
                LloroAlNacer = salud.LloroAlNacer,
                Enfermedades = salud.Enfermedades,
                Alergias = salud.Alergias,
                TipoAlergia = salud.TipoAlergia,
                Discapacidad = salud.Discapacidad,
                TipoDiscapacidad = salud.TipoDiscapacidad,
                CuidadosEnfermedad = salud.CuidadosEnfermedad,
                Observaciones = salud.Observaciones
            };

            return CreatedAtAction(
                nameof(GetSalud),
                new { id = salud.IdSalud },
                respuesta);
        }

        // PUT: api/Saluds/1
        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.SaludGestionar)]
        public async Task<IActionResult> PutSalud(
            int id,
            SaludRequest request)
        {
            var salud = await _context.Saluds
                .FirstOrDefaultAsync(s => s.IdSalud == id);

            if (salud == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de salud no existe."
                });
            }

            var ninoExiste = await _context.Ninos
                .AnyAsync(n => n.IdNino == request.IdNino);

            if (!ninoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El niño indicado no existe."
                });
            }

            salud.IdNino = request.IdNino;
            salud.NacimientoTermino = request.NacimientoTermino;
            salud.TipoParto = request.TipoParto;
            salud.LloroAlNacer = request.LloroAlNacer;
            salud.Enfermedades = request.Enfermedades;
            salud.Alergias = request.Alergias;
            salud.TipoAlergia = request.TipoAlergia;
            salud.Discapacidad = request.Discapacidad;
            salud.TipoDiscapacidad = request.TipoDiscapacidad;
            salud.CuidadosEnfermedad = request.CuidadosEnfermedad;
            salud.Observaciones = request.Observaciones;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Saluds/1
        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.SaludGestionar)]
        public async Task<IActionResult> DeleteSalud(int id)
        {
            var salud = await _context.Saluds
                .FirstOrDefaultAsync(s => s.IdSalud == id);

            if (salud == null)
            {
                return NotFound(new
                {
                    mensaje = "El registro de salud no existe."
                });
            }

            _context.Saluds.Remove(salud);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class SaludRequest
    {
        public int IdNino { get; set; }

        public string? NacimientoTermino { get; set; }

        public string? TipoParto { get; set; }

        public bool? LloroAlNacer { get; set; }

        public string? Enfermedades { get; set; }

        public bool? Alergias { get; set; }

        public string? TipoAlergia { get; set; }

        public bool? Discapacidad { get; set; }

        public string? TipoDiscapacidad { get; set; }

        public string? CuidadosEnfermedad { get; set; }

        public string? Observaciones { get; set; }
    }

    public class SaludResponse
    {
        public int IdSalud { get; set; }

        public int IdNino { get; set; }

        public string? NacimientoTermino { get; set; }

        public string? TipoParto { get; set; }

        public bool? LloroAlNacer { get; set; }

        public string? Enfermedades { get; set; }

        public bool? Alergias { get; set; }

        public string? TipoAlergia { get; set; }

        public bool? Discapacidad { get; set; }

        public string? TipoDiscapacidad { get; set; }

        public string? CuidadosEnfermedad { get; set; }

        public string? Observaciones { get; set; }
    }
}
