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
    public class NinoFamiliarsController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public NinoFamiliarsController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/NinoFamiliars
        [HttpGet]
        [Authorize(Policy = ApiPermissions.FamiliaresVer)]
        public async Task<ActionResult<IEnumerable<NinoFamiliarResponse>>> GetNinoFamiliars()
        {
            var relaciones = await _context.NinoFamiliars
                .Select(nf => new NinoFamiliarResponse
                {
                    IdNino = nf.IdNino,
                    IdFamiliar = nf.IdFamiliar,
                    Parentesco = nf.Parentesco
                })
                .ToListAsync();

            return Ok(relaciones);
        }

        // GET: api/NinoFamiliars/1/2
        [HttpGet("{idNino}/{idFamiliar}")]
        [Authorize(Policy = ApiPermissions.FamiliaresVer)]
        public async Task<ActionResult<NinoFamiliarResponse>> GetNinoFamiliar(
            int idNino,
            int idFamiliar)
        {
            var relacion = await _context.NinoFamiliars
                .Where(nf =>
                    nf.IdNino == idNino &&
                    nf.IdFamiliar == idFamiliar)
                .Select(nf => new NinoFamiliarResponse
                {
                    IdNino = nf.IdNino,
                    IdFamiliar = nf.IdFamiliar,
                    Parentesco = nf.Parentesco
                })
                .FirstOrDefaultAsync();

            if (relacion == null)
            {
                return NotFound(new
                {
                    mensaje = "La relación niño-familiar no existe."
                });
            }

            return Ok(relacion);
        }

        // POST: api/NinoFamiliars
        [HttpPost]
        [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
        public async Task<ActionResult<NinoFamiliarResponse>> PostNinoFamiliar(
            NinoFamiliarRequest request)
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

            // Verificar que exista el familiar
            var familiarExiste = await _context.Familiars
                .AnyAsync(f => f.IdFamiliar == request.IdFamiliar);

            if (!familiarExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El familiar indicado no existe."
                });
            }

            // Verificar si ya existe la relación
            var relacionExiste = await _context.NinoFamiliars
                .AnyAsync(nf =>
                    nf.IdNino == request.IdNino &&
                    nf.IdFamiliar == request.IdFamiliar);

            if (relacionExiste)
            {
                return BadRequest(new
                {
                    mensaje = "Esta relación entre el niño y el familiar ya existe."
                });
            }

            var ninoFamiliar = new NinoFamiliar
            {
                IdNino = request.IdNino,
                IdFamiliar = request.IdFamiliar,
                Parentesco = request.Parentesco
            };

            _context.NinoFamiliars.Add(ninoFamiliar);

            await _context.SaveChangesAsync();

            var respuesta = new NinoFamiliarResponse
            {
                IdNino = ninoFamiliar.IdNino,
                IdFamiliar = ninoFamiliar.IdFamiliar,
                Parentesco = ninoFamiliar.Parentesco
            };

            return CreatedAtAction(
                nameof(GetNinoFamiliar),
                new
                {
                    idNino = ninoFamiliar.IdNino,
                    idFamiliar = ninoFamiliar.IdFamiliar
                },
                respuesta);
        }

        // PUT: api/NinoFamiliars/1/2
        [HttpPut("{idNino}/{idFamiliar}")]
        [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
        public async Task<IActionResult> PutNinoFamiliar(
            int idNino,
            int idFamiliar,
            NinoFamiliarRequest request)
        {
            if (idNino != request.IdNino ||
                idFamiliar != request.IdFamiliar)
            {
                return BadRequest(new
                {
                    mensaje = "Los IDs de la URL no coinciden con los datos enviados."
                });
            }

            var ninoFamiliar = await _context.NinoFamiliars
                .FirstOrDefaultAsync(nf =>
                    nf.IdNino == idNino &&
                    nf.IdFamiliar == idFamiliar);

            if (ninoFamiliar == null)
            {
                return NotFound(new
                {
                    mensaje = "La relación niño-familiar no existe."
                });
            }

            ninoFamiliar.Parentesco = request.Parentesco;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/NinoFamiliars/1/2
        [HttpDelete("{idNino}/{idFamiliar}")]
        [Authorize(Policy = ApiPermissions.FamiliaresGestionar)]
        public async Task<IActionResult> DeleteNinoFamiliar(
            int idNino,
            int idFamiliar)
        {
            var ninoFamiliar = await _context.NinoFamiliars
                .FirstOrDefaultAsync(nf =>
                    nf.IdNino == idNino &&
                    nf.IdFamiliar == idFamiliar);

            if (ninoFamiliar == null)
            {
                return NotFound(new
                {
                    mensaje = "La relación niño-familiar no existe."
                });
            }

            _context.NinoFamiliars.Remove(ninoFamiliar);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // DTO para recibir datos
    public class NinoFamiliarRequest
    {
        public int IdNino { get; set; }

        public int IdFamiliar { get; set; }

        public string Parentesco { get; set; } = null!;
    }

    // DTO para devolver datos
    public class NinoFamiliarResponse
    {
        public int IdNino { get; set; }

        public int IdFamiliar { get; set; }

        public string Parentesco { get; set; } = null!;
    }
}