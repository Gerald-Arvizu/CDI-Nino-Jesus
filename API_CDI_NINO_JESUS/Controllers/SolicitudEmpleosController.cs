using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using API_CDI_NINO_JESUS.DTOs;
using API_CDI_NINO_JESUS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesEmpleoController : ControllerBase
    {
        private readonly CdiPersonalContext _context;
        private readonly ILogger<SolicitudesEmpleoController> _logger;

        public SolicitudesEmpleoController(
            CdiPersonalContext context,
            ILogger<SolicitudesEmpleoController> logger)
        {
            _context = context;
            _logger = logger;
        }


        // ==========================================
        // GET: api/SolicitudesEmpleo
        // Obtener todas las solicitudes
        // ==========================================
        [HttpGet]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoVer)]
        public async Task<ActionResult<IEnumerable<SolicitudEmpleo>>> GetSolicitudes()
        {
            var solicitudes = await _context.SolicitudEmpleos
                .Include(s => s.IdCargoNavigation)
                .ToListAsync();

            return Ok(solicitudes);
        }


        // ==========================================
        // GET: api/SolicitudesEmpleo/5
        // Obtener una solicitud por ID
        // ==========================================
        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoVer)]
        public async Task<ActionResult<SolicitudEmpleo>> GetSolicitud(int id)
        {
            var solicitud = await _context.SolicitudEmpleos
                .Include(s => s.IdCargoNavigation)
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }

            return Ok(solicitud);
        }


        // ==========================================
        // GET: api/SolicitudesEmpleo/cargos
        // Obtener cargos activos
        // ==========================================
        [HttpGet("cargos")]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoVer)]
        public async Task<ActionResult> GetCargos()
        {
            var cargos = await _context.Cargos
                .Where(c => c.Activo)
                .Select(c => new
                {
                    c.IdCargo,
                    c.NombreCargo,
                    c.Descripcion
                })
                .ToListAsync();

            return Ok(cargos);
        }


        // ==========================================
        // GET: api/SolicitudesEmpleo/cargos-publicos
        // Catálogo mínimo para el formulario público
        // ==========================================
        [HttpGet("cargos-publicos")]
        [AllowAnonymous]
        public async Task<ActionResult> GetCargosPublicos()
        {
            var cargos = await _context.Cargos
                .AsNoTracking()
                .Where(c => c.Activo)
                .OrderBy(c => c.NombreCargo)
                .Select(c => new
                {
                    c.IdCargo,
                    c.NombreCargo
                })
                .ToListAsync();

            return Ok(cargos);
        }


        // ==========================================
        // POST: api/SolicitudesEmpleo/postulacion-publica
        // Recibe únicamente datos aportados por el candidato
        // ==========================================
        [HttpPost("postulacion-publica")]
        [AllowAnonymous]
        public async Task<ActionResult> CrearPostulacionPublica(
            [FromBody] PostulacionPublicaSolicitudDto dto)
        {
            var cargoDisponible = await _context.Cargos
                .AnyAsync(c => c.IdCargo == dto.IdCargo && c.Activo);

            if (!cargoDisponible)
            {
                return BadRequest(new
                {
                    mensaje = "El cargo seleccionado ya no está disponible. Elija otro cargo."
                });
            }

            var solicitud = new SolicitudEmpleo
            {
                FechaSolicitud = DateOnly.FromDateTime(DateTime.UtcNow),
                NombresApellidos = dto.NombresApellidos.Trim(),
                LugarNacimiento = dto.LugarNacimiento,
                FechaNacimiento = dto.FechaNacimiento,
                Direccion = dto.Direccion,
                Cedula = dto.Cedula,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                EstadoCivil = dto.EstadoCivil,
                ProfesionOficio = dto.ProfesionOficio,
                NombreConyuge = dto.NombreConyuge,
                OcupacionConyuge = dto.OcupacionConyuge,
                LugarTrabajoConyuge = dto.LugarTrabajoConyuge,
                IdCargo = dto.IdCargo,
                EstadoSolicitud = "Pendiente"
            };

            _context.SolicitudEmpleos.Add(solicitud);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(
                    exception,
                    "No se pudo guardar una postulación pública de empleo para el cargo {IdCargo}.",
                    dto.IdCargo);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensaje = "No fue posible guardar la solicitud en este momento. Inténtelo más tarde."
                });
            }

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "La solicitud de empleo fue recibida correctamente."
            });
        }


        // ==========================================
        // POST: api/SolicitudesEmpleo
        // Crear una solicitud
        // ==========================================
        [HttpPost]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoGestionar)]
        public async Task<ActionResult> CrearSolicitud(
            SolicitudEmpleoRequest request)
        {
            // Verificar que el cargo exista
            var cargoExiste = await _context.Cargos
                .AnyAsync(c => c.IdCargo == request.IdCargo);

            if (!cargoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El cargo seleccionado no existe."
                });
            }


            // Crear la solicitud
            var solicitud = new SolicitudEmpleo
            {
                FechaSolicitud = request.FechaSolicitud,

                NombresApellidos = request.NombresApellidos,

                LugarNacimiento = request.LugarNacimiento,

                FechaNacimiento = request.FechaNacimiento,

                Direccion = request.Direccion,

                Cedula = request.Cedula,

                Telefono = request.Telefono,

                Correo = request.Correo,

                EstadoCivil = request.EstadoCivil,

                ProfesionOficio = request.ProfesionOficio,

                NombreConyuge = request.NombreConyuge,

                OcupacionConyuge = request.OcupacionConyuge,

                LugarTrabajoConyuge = request.LugarTrabajoConyuge,

                IdCargo = request.IdCargo,

                EstadoSolicitud = request.EstadoSolicitud,

                Observaciones = request.Observaciones
            };


            // Guardar en PostgreSQL
            _context.SolicitudEmpleos.Add(solicitud);

            await _context.SaveChangesAsync();


            // Devolver la solicitud creada
            return CreatedAtAction(
                nameof(GetSolicitud),
                new { id = solicitud.IdSolicitud },
                solicitud
            );
        }


        // ==========================================
        // PUT: api/SolicitudesEmpleo/5
        // Modificar una solicitud
        // ==========================================
        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoGestionar)]
        public async Task<ActionResult> EditarSolicitud(
            int id,
            SolicitudEmpleoRequest request)
        {
            // Buscar la solicitud
            var solicitud = await _context.SolicitudEmpleos
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }


            // Verificar que el cargo exista
            var cargoExiste = await _context.Cargos
                .AnyAsync(c => c.IdCargo == request.IdCargo);

            if (!cargoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El cargo seleccionado no existe."
                });
            }


            // ==========================================
            // ACTUALIZAR DATOS
            // ==========================================

            solicitud.FechaSolicitud =
                request.FechaSolicitud;

            solicitud.NombresApellidos =
                request.NombresApellidos;

            solicitud.LugarNacimiento =
                request.LugarNacimiento;

            solicitud.FechaNacimiento =
                request.FechaNacimiento;

            solicitud.Direccion =
                request.Direccion;

                solicitud.Cedula =
                request.Cedula;

            solicitud.Telefono =
                request.Telefono;

            solicitud.Correo =
                request.Correo;

            solicitud.EstadoCivil =
                request.EstadoCivil;

            solicitud.ProfesionOficio =
                request.ProfesionOficio;

            solicitud.NombreConyuge =
                request.NombreConyuge;

            solicitud.OcupacionConyuge =
                request.OcupacionConyuge;

            solicitud.LugarTrabajoConyuge =
                request.LugarTrabajoConyuge;

            solicitud.IdCargo =
                request.IdCargo;

            solicitud.EstadoSolicitud =
                request.EstadoSolicitud;

            solicitud.Observaciones =
                request.Observaciones;


            // Guardar cambios
            await _context.SaveChangesAsync();


            // Devolver respuesta
            return Ok(new
            {
                mensaje = "Solicitud actualizada correctamente.",
                solicitud = solicitud
            });
        }


        // ==========================================
        // DELETE: api/SolicitudesEmpleo/5
        // Eliminar una solicitud
        // ==========================================
        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.SolicitudesEmpleoGestionar)]
        public async Task<ActionResult> EliminarSolicitud(int id)
        {
            // Buscar la solicitud
            var solicitud = await _context.SolicitudEmpleos
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            // Verificar que exista
            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }


            // Eliminar solicitud
            _context.SolicitudEmpleos.Remove(solicitud);


            // Guardar cambios en PostgreSQL
            await _context.SaveChangesAsync();


            // Respuesta
            return Ok(new
            {
                mensaje = "Solicitud eliminada correctamente."
            });
        }
    }
}
