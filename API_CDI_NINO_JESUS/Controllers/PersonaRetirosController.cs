using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaRetirosController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public PersonaRetirosController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/PersonaRetiros
        [HttpGet]
        [Authorize(Policy = ApiPermissions.RetirosVer)]
        public async Task<ActionResult<IEnumerable<PersonaRetiroResponse>>> GetPersonaRetiros()
        {
            var personas = await _context.PersonaRetiros
                .Select(pr => new PersonaRetiroResponse
                {
                    IdPersonaRetiro = pr.IdPersonaRetiro,
                    IdMatricula = pr.IdMatricula,
                    Nombre = pr.Nombre,
                    Apellido = pr.Apellido,
                    Parentesco = pr.Parentesco,
                    Telefono = pr.Telefono,
                    HorarioRetiro = pr.HorarioRetiro,
                    EsAutorizada = pr.EsAutorizada,
                    Observaciones = pr.Observaciones
                })
                .ToListAsync();

            return Ok(personas);
        }

        // GET: api/PersonaRetiros/1
        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.RetirosVer)]
        public async Task<ActionResult<PersonaRetiroResponse>> GetPersonaRetiro(int id)
        {
            var persona = await _context.PersonaRetiros
                .Where(pr => pr.IdPersonaRetiro == id)
                .Select(pr => new PersonaRetiroResponse
                {
                    IdPersonaRetiro = pr.IdPersonaRetiro,
                    IdMatricula = pr.IdMatricula,
                    Nombre = pr.Nombre,
                    Apellido = pr.Apellido,
                    Parentesco = pr.Parentesco,
                    Telefono = pr.Telefono,
                    HorarioRetiro = pr.HorarioRetiro,
                    EsAutorizada = pr.EsAutorizada,
                    Observaciones = pr.Observaciones
                })
                .FirstOrDefaultAsync();

            if (persona == null)
            {
                return NotFound(new
                {
                    mensaje = "La persona autorizada para retiro no existe."
                });
            }

            return Ok(persona);
        }

        // POST: api/PersonaRetiros
        [HttpPost]
        [Authorize(Policy = ApiPermissions.RetirosGestionar)]
        public async Task<ActionResult<PersonaRetiroResponse>> PostPersonaRetiro(
            PersonaRetiroRequest request)
        {
            // Verificar que exista la matrícula
            var matriculaExiste = await _context.Matriculas
                .AnyAsync(m => m.IdMatricula == request.IdMatricula);

            if (!matriculaExiste)
            {
                return BadRequest(new
                {
                    mensaje = "La matrícula indicada no existe."
                });
            }

            var personaRetiro = new PersonaRetiro
            {
                IdMatricula = request.IdMatricula,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Parentesco = request.Parentesco,
                Telefono = request.Telefono,
                HorarioRetiro = request.HorarioRetiro,
                EsAutorizada = request.EsAutorizada,
                Observaciones = request.Observaciones
            };

            _context.PersonaRetiros.Add(personaRetiro);

            await _context.SaveChangesAsync();

            var respuesta = new PersonaRetiroResponse
            {
                IdPersonaRetiro = personaRetiro.IdPersonaRetiro,
                IdMatricula = personaRetiro.IdMatricula,
                Nombre = personaRetiro.Nombre,
                Apellido = personaRetiro.Apellido,
                Parentesco = personaRetiro.Parentesco,
                Telefono = personaRetiro.Telefono,
                HorarioRetiro = personaRetiro.HorarioRetiro,
                EsAutorizada = personaRetiro.EsAutorizada,
                Observaciones = personaRetiro.Observaciones
            };

            return CreatedAtAction(
                nameof(GetPersonaRetiro),
                new { id = personaRetiro.IdPersonaRetiro },
                respuesta);
        }

        // PUT: api/PersonaRetiros/1
        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.RetirosGestionar)]
        public async Task<IActionResult> PutPersonaRetiro(
            int id,
            PersonaRetiroRequest request)
        {
            var personaRetiro = await _context.PersonaRetiros
                .FirstOrDefaultAsync(pr => pr.IdPersonaRetiro == id);

            if (personaRetiro == null)
            {
                return NotFound(new
                {
                    mensaje = "La persona autorizada para retiro no existe."
                });
            }

            // Verificar que exista la matrícula
            var matriculaExiste = await _context.Matriculas
                .AnyAsync(m => m.IdMatricula == request.IdMatricula);

            if (!matriculaExiste)
            {
                return BadRequest(new
                {
                    mensaje = "La matrícula indicada no existe."
                });
            }

            personaRetiro.IdMatricula = request.IdMatricula;
            personaRetiro.Nombre = request.Nombre;
            personaRetiro.Apellido = request.Apellido;
            personaRetiro.Parentesco = request.Parentesco;
            personaRetiro.Telefono = request.Telefono;
            personaRetiro.HorarioRetiro = request.HorarioRetiro;
            personaRetiro.EsAutorizada = request.EsAutorizada;
            personaRetiro.Observaciones = request.Observaciones;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/PersonaRetiros/1
        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.RetirosGestionar)]
        public async Task<IActionResult> DeletePersonaRetiro(int id)
        {
            var personaRetiro = await _context.PersonaRetiros
                .FirstOrDefaultAsync(pr => pr.IdPersonaRetiro == id);

            if (personaRetiro == null)
            {
                return NotFound(new
                {
                    mensaje = "La persona autorizada para retiro no existe."
                });
            }

            return Conflict(new { mensaje = "La autorización está asociada al historial de una matrícula y no se elimina. Edite su estado o vigencia." });
        }
    }

    // DTO para recibir datos
    public class PersonaRetiroRequest
    {
        public int IdMatricula { get; set; }

        public string Nombre { get; set; } = null!;

        public string Apellido { get; set; } = null!;

        public string Parentesco { get; set; } = null!;

        public string? Telefono { get; set; }

        public string? HorarioRetiro { get; set; }

        public bool EsAutorizada { get; set; }

        public string? Observaciones { get; set; }
    }

    // DTO para devolver datos
    public class PersonaRetiroResponse
    {
        public int IdPersonaRetiro { get; set; }

        public int IdMatricula { get; set; }

        public string Nombre { get; set; } = null!;

        public string Apellido { get; set; } = null!;

        public string Parentesco { get; set; } = null!;

        public string? Telefono { get; set; }

        public string? HorarioRetiro { get; set; }

        public bool EsAutorizada { get; set; }

        public string? Observaciones { get; set; }
    }
}
