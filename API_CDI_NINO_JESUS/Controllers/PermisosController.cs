using API_CDI_NINO_JESUS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;

namespace API_CDI_NINO_JESUS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PermisosController : ControllerBase
    {
        private readonly CdiNinoJesusContext _context;

        public PermisosController(CdiNinoJesusContext context)
        {
            _context = context;
        }

        // GET: api/Permisos
        [HttpGet]
        [Authorize(Policy = ApiPermissions.PermisosVer)]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisos()
        {
            return await _context.Permisos.ToListAsync();
        }

        // GET: api/Permisos/1
        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.PermisosVer)]
        public async Task<ActionResult<Permiso>> GetPermiso(int id)
        {
            var permiso = await _context.Permisos
                .FirstOrDefaultAsync(p => p.IdPermiso == id);

            if (permiso == null)
            {
                return NotFound(new
                {
                    mensaje = "El permiso no existe."
                });
            }

            return permiso;
        }

        // POST: api/Permisos
        [HttpPost]
        [Authorize(Policy = ApiPermissions.PermisosGestionar)]
        public async Task<ActionResult<Permiso>> PostPermiso(Permiso permiso)
        {
            _context.Permisos.Add(permiso);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetPermiso),
                new { id = permiso.IdPermiso },
                permiso);
        }

        // PUT: api/Permisos/1
        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.PermisosGestionar)]
        public async Task<IActionResult> PutPermiso(
            int id,
            Permiso permiso)
        {
            if (id != permiso.IdPermiso)
            {
                return BadRequest(new
                {
                    mensaje = "El ID de la URL no coincide con el ID del permiso."
                });
            }

            var existe = await _context.Permisos
                .AnyAsync(p => p.IdPermiso == id);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "El permiso no existe."
                });
            }

            _context.Entry(permiso).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Permisos/1
        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.PermisosGestionar)]
        public async Task<IActionResult> DeletePermiso(int id)
        {
            var permiso = await _context.Permisos
                .FirstOrDefaultAsync(p => p.IdPermiso == id);

            if (permiso == null)
            {
                return NotFound(new
                {
                    mensaje = "El permiso no existe."
                });
            }

            _context.Permisos.Remove(permiso);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}