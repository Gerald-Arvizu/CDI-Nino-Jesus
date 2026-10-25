using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using API_CDI_NINO_JESUS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CDI_NINO_JESUS;
using Microsoft.AspNetCore.Authorization;

namespace API_CDI_NINO_JESUS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly CdiPersonalContext _context;

        public EmpleadosController(CdiPersonalContext context)
        {
            _context = context;
        }


        // ==========================================
        // GET: api/Empleados
        // Obtener todos los empleados
        // ==========================================
        [HttpGet]
        [Authorize(Policy = ApiPermissions.EmpleadosVer)]
        public async Task<ActionResult> GetEmpleados()
        {
            var empleados = await _context.Empleados
                .Include(e => e.IdCargoNavigation)
                .Include(e => e.IdSolicitudNavigation)
                .Select(e => new
                {
                    e.IdEmpleado,

                    e.IdSolicitud,

                    e.IdCargo,

                    NombreCargo = e.IdCargoNavigation != null
                        ? e.IdCargoNavigation.NombreCargo
                        : null,

                    e.Nombres,

                    e.Apellidos,

                    e.Cedula,

                    e.FechaNacimiento,

                    e.Telefono,

                    e.Correo,

                    e.Direccion,

                    e.FechaIngreso,

                    e.Estado,

                    e.Observaciones
                })
                .ToListAsync();

            return Ok(empleados);
        }


        // ==========================================
        // GET: api/Empleados/5
        // Obtener un empleado por ID
        // ==========================================
        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.EmpleadosVer)]
        public async Task<ActionResult> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.IdCargoNavigation)
                .Include(e => e.IdSolicitudNavigation)
                .Where(e => e.IdEmpleado == id)
                .Select(e => new
                {
                    e.IdEmpleado,

                    e.IdSolicitud,

                    e.IdCargo,

                    NombreCargo = e.IdCargoNavigation != null
                        ? e.IdCargoNavigation.NombreCargo
                        : null,

                    e.Nombres,

                    e.Apellidos,

                    e.Cedula,

                    e.FechaNacimiento,

                    e.Telefono,

                    e.Correo,

                    e.Direccion,

                    e.FechaIngreso,

                    e.Estado,

                    e.Observaciones
                })
                .FirstOrDefaultAsync();

            if (empleado == null)
            {
                return NotFound(new
                {
                    mensaje = "El empleado no existe."
                });
            }

            return Ok(empleado);
        }


        // ==========================================
        // GET:
        // api/Empleados/solicitudes-disponibles
        // Obtener solicitudes aprobadas sin empleado
        // ==========================================
        [HttpGet("solicitudes-disponibles")]
        [Authorize(Policy = ApiPermissions.EmpleadosVer)]
        public async Task<ActionResult> GetSolicitudesDisponibles()
        {
            var solicitudes = await _context.SolicitudEmpleos
                .Where(s => s.EstadoSolicitud == "Aprobada")
                .Where(s =>
                    !_context.Empleados
                        .Any(e => e.IdSolicitud == s.IdSolicitud))
                .Include(s => s.IdCargoNavigation)
                .ToListAsync();

            return Ok(solicitudes);
        }


        // ==========================================
        // POST: api/Empleados
        // Crear empleado
        // ==========================================
        [HttpPost]
        [Authorize(Policy = ApiPermissions.EmpleadosCrear)]
        public async Task<ActionResult> CrearEmpleado(
            EmpleadoRequest request)
        {
            // ==========================================
            // Verificar que el cargo exista
            // ==========================================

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
            // Verificar solicitud si fue proporcionada
            // ==========================================

            if (request.IdSolicitud.HasValue)
            {
                var solicitudExiste =
                    await _context.SolicitudEmpleos
                        .AnyAsync(s =>
                            s.IdSolicitud ==
                            request.IdSolicitud.Value);

                if (!solicitudExiste)
                {
                    return BadRequest(new
                    {
                        mensaje =
                            "La solicitud de empleo indicada no existe."
                    });
                }


                // ==========================================
                // Verificar que la solicitud no tenga empleado
                // ==========================================

                var solicitudYaTieneEmpleado =
                    await _context.Empleados
                        .AnyAsync(e =>
                            e.IdSolicitud ==
                            request.IdSolicitud.Value);

                if (solicitudYaTieneEmpleado)
                {
                    return BadRequest(new
                    {
                        mensaje =
                            "La solicitud de empleo ya está asociada a un empleado."
                    });
                }
            }


            // ==========================================
            // Verificar que la cédula no esté registrada
            // ==========================================

            var cedulaExiste = await _context.Empleados
                .AnyAsync(e =>
                    e.Cedula == request.Cedula);

            if (cedulaExiste)
            {
                return BadRequest(new
                {
                    mensaje =
                        "Ya existe un empleado registrado con esa cédula."
                });
            }


            // ==========================================
            // Crear empleado
            // ==========================================

            var empleado = new Empleado
            {
                IdSolicitud = request.IdSolicitud,

                IdCargo = request.IdCargo,

                Nombres = request.Nombres,

                Apellidos = request.Apellidos,

                Cedula = request.Cedula,

                FechaNacimiento = request.FechaNacimiento,

                Telefono = request.Telefono,

                Correo = request.Correo,

                Direccion = request.Direccion,

                FechaIngreso = request.FechaIngreso,

                Estado = request.Estado,

                Observaciones = request.Observaciones
            };


            // ==========================================
            // Guardar en la base de datos
            // ==========================================

            _context.Empleados.Add(empleado);

            await _context.SaveChangesAsync();


            // ==========================================
            // Devolver empleado creado
            // ==========================================

            return CreatedAtAction(
                nameof(GetEmpleado),
                new { id = empleado.IdEmpleado },
                empleado
            );
        }


        // ==========================================
        // PUT: api/Empleados/5
        // Modificar empleado
        // ==========================================
        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.EmpleadosEditar)]
        public async Task<ActionResult> EditarEmpleado(
            int id,
            EmpleadoRequest request)
        {
            // ==========================================
            // Buscar empleado
            // ==========================================

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e =>
                    e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound(new
                {
                    mensaje = "El empleado no existe."
                });
            }


            // ==========================================
            // Verificar cargo
            // ==========================================

            var cargoExiste = await _context.Cargos
                .AnyAsync(c =>
                    c.IdCargo == request.IdCargo);

            if (!cargoExiste)
            {
                return BadRequest(new
                {
                    mensaje =
                        "El cargo seleccionado no existe."
                });
            }


            // ==========================================
            // Verificar solicitud
            // ==========================================

            if (request.IdSolicitud.HasValue)
            {
                var solicitudExiste =
                    await _context.SolicitudEmpleos
                        .AnyAsync(s =>
                            s.IdSolicitud ==
                            request.IdSolicitud.Value);

                if (!solicitudExiste)
                {
                    return BadRequest(new
                    {
                        mensaje =
                            "La solicitud de empleo indicada no existe."
                    });
                }


                // ==========================================
                // Verificar que no esté asociada a otro empleado
                // ==========================================

                var solicitudYaTieneOtroEmpleado =
                    await _context.Empleados
                        .AnyAsync(e =>
                            e.IdSolicitud ==
                            request.IdSolicitud.Value &&
                            e.IdEmpleado != id);

                if (solicitudYaTieneOtroEmpleado)
                {
                    return BadRequest(new
                    {
                        mensaje =
                            "La solicitud de empleo ya está asociada a otro empleado."
                    });
                }
            }


            // ==========================================
            // Verificar cédula duplicada
            // ==========================================

            var cedulaExiste =
                await _context.Empleados
                    .AnyAsync(e =>
                        e.Cedula == request.Cedula &&
                        e.IdEmpleado != id);

            if (cedulaExiste)
            {
                return BadRequest(new
                {
                    mensaje =
                        "Ya existe otro empleado con esa cédula."
                });
            }


            // ==========================================
            // Actualizar datos
            // ==========================================

            empleado.IdSolicitud =
                request.IdSolicitud;

            empleado.IdCargo =
                request.IdCargo;

            empleado.Nombres =
                request.Nombres;

            empleado.Apellidos =
                request.Apellidos;

            empleado.Cedula =
                request.Cedula;

            empleado.FechaNacimiento =
                request.FechaNacimiento;

            empleado.Telefono =
                request.Telefono;

            empleado.Correo =
                request.Correo;

            empleado.Direccion =
                request.Direccion;

            empleado.FechaIngreso =
                request.FechaIngreso;

            empleado.Estado =
                request.Estado;

            empleado.Observaciones =
                request.Observaciones;


            // ==========================================
            // Guardar cambios
            // ==========================================

            await _context.SaveChangesAsync();


            // ==========================================
            // Respuesta
            // ==========================================

            return Ok(new
            {
                mensaje =
                    "Empleado actualizado correctamente.",

                empleado = empleado
            });
        }


        // ==========================================
        // PUT: api/Empleados/5/dar-de-baja
        // Dar de baja empleado
        // ==========================================
        [HttpPut("{id}/dar-de-baja")]
        [Authorize(Policy = ApiPermissions.EmpleadosEditar)]
        public async Task<ActionResult> DarDeBajaEmpleado(
            int id)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e =>
                    e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound(new
                {
                    mensaje =
                        "El empleado no existe."
                });
            }


            empleado.Estado = "Baja";

            await _context.SaveChangesAsync();


            return Ok(new
            {
                mensaje =
                    "Empleado dado de baja correctamente.",

                empleado
            });
        }


        // ==========================================
        // DELETE: api/Empleados/5
        // Eliminar empleado
        // ==========================================
        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.EmpleadosEliminar)]
        public async Task<ActionResult> EliminarEmpleado(
            int id)
        {
            // ==========================================
            // Buscar empleado
            // ==========================================

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e =>
                    e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound(new
                {
                    mensaje =
                        "El empleado no existe."
                });
            }


            // ==========================================
            // Eliminar empleado
            // ==========================================

            _context.Empleados.Remove(empleado);

            await _context.SaveChangesAsync();


            // ==========================================
            // Respuesta
            // ==========================================

            return Ok(new
            {
                mensaje =
                    "Empleado eliminado correctamente."
            });
        }
    }
}