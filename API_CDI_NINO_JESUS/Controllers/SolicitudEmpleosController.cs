using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using API_CDI_NINO_JESUS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesEmpleoController : ControllerBase
    {
        private readonly CdiPersonalContext _context;

        public SolicitudesEmpleoController(CdiPersonalContext context)
        {
            _context = context;
        }


        // ==========================================
        // GET: api/SolicitudesEmpleo
        // Obtener todas las solicitudes
        // ==========================================
        [HttpGet]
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
        // POST: api/SolicitudesEmpleo
        // Crear una solicitud
        // ==========================================
        [HttpPost]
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