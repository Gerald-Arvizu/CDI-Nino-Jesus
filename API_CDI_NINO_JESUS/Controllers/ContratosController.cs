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
    public class ContratosController : ControllerBase
    {
        private readonly CdiPersonalContext _context;
        private readonly ILogger<ContratosController> _logger;

        public ContratosController(CdiPersonalContext context, ILogger<ContratosController> logger)
        {
            _context = context;
            _logger = logger;
        }


        // ==========================================
        // GET: api/Contratos
        // Obtener todos los contratos
        // ==========================================

        [HttpGet]
        [Authorize(Policy = ApiPermissions.ContratosVer)]
        public async Task<ActionResult> GetContratos()
        {
            var contratos = await _context.Contratos
                .Include(c => c.IdEmpleadoNavigation)
                .Include(c => c.IdCargoNavigation)
                .Select(c => new
                {
                    c.IdContrato,
                    c.IdEmpleado,
                    NombresEmpleado = c.IdEmpleadoNavigation.Nombres,
                    ApellidosEmpleado = c.IdEmpleadoNavigation.Apellidos,
                    c.IdCargo,
                    NombreCargo = c.IdCargoNavigation.NombreCargo,
                    c.FechaInicio,
                    c.FechaFin,
                    c.PeriodoPruebaMeses,
                    c.Salario,
                    c.TipoContrato,
                    c.Jornada,
                    c.Estado,
                    c.FechaFirma,
                    c.Observaciones
                })
                .ToListAsync();

            return Ok(contratos);
        }


        // ==========================================
        // GET: api/Contratos/5
        // Obtener un contrato por ID
        // ==========================================

        [HttpGet("{id}")]
        [Authorize(Policy = ApiPermissions.ContratosVer)]
        public async Task<ActionResult<Contrato>> GetContrato(int id)
        {
            var contrato = await _context.Contratos
                .Include(c => c.IdEmpleadoNavigation)
                .Include(c => c.IdCargoNavigation)
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null)
            {
                return NotFound(new
                {
                    mensaje = "El contrato no existe."
                });
            }

            return Ok(contrato);
        }


        // ==========================================
        // GET: api/Contratos/empleados
        // Obtener empleados para registrar contrato
        // ==========================================

        [HttpGet("empleados")]
        [Authorize(Policy = ApiPermissions.ContratosVer)]
        public async Task<ActionResult> GetEmpleados()
        {
            var empleados = await _context.Empleados
                .Where(e => e.Estado == "Activo")
                .Select(e => new
                {
                    e.IdEmpleado,
                    e.Nombres,
                    e.Apellidos,
                    e.IdCargo
                })
                .ToListAsync();

            return Ok(empleados);
        }


        // ==========================================
        // GET: api/Contratos/cargos
        // Obtener cargos activos
        // ==========================================

        [HttpGet("cargos")]
        [Authorize(Policy = ApiPermissions.ContratosVer)]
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
        // POST: api/Contratos
        // Crear contrato
        // ==========================================

        [HttpPost]
        [Authorize(Policy = ApiPermissions.ContratosGestionar)]
        public async Task<ActionResult> CrearContrato([FromBody] ContratoCreateRequest contrato)
        {
            // ==========================================
            // VERIFICAR EMPLEADO
            // ==========================================

            var empleadoExiste = await _context.Empleados
                .AnyAsync(e => e.IdEmpleado == contrato.IdEmpleado);

            if (!empleadoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El empleado seleccionado no existe."
                });
            }


            // ==========================================
            // VERIFICAR CARGO
            // ==========================================

            var cargoExiste = await _context.Cargos
                .AnyAsync(c => c.IdCargo == contrato.IdCargo);

            if (!cargoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El cargo seleccionado no existe."
                });
            }


            // ==========================================
            // CREAR CONTRATO
            // ==========================================

            var nuevoContrato = new Contrato
            {
                IdEmpleado = contrato.IdEmpleado,

                IdCargo = contrato.IdCargo,

                FechaInicio = contrato.FechaInicio,

                FechaFin = contrato.FechaFin,

                PeriodoPruebaMeses = contrato.PeriodoPruebaMeses,

                Salario = contrato.Salario,

                TipoContrato = contrato.TipoContrato,

                Jornada = contrato.Jornada,

                Estado = string.IsNullOrWhiteSpace(contrato.Estado)
                    ? "Activo"
                    : contrato.Estado,

                FechaFirma = contrato.FechaFirma,

                Observaciones = contrato.Observaciones
            };


            _context.Contratos.Add(nuevoContrato);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var traceId = HttpContext.TraceIdentifier;
                _logger.LogError(ex,
                    "Error al guardar contrato. TraceId={TraceId}, IdEmpleado={IdEmpleado}, IdCargo={IdCargo}, FechaInicio={FechaInicio}, FechaFin={FechaFin}, Salario={Salario}",
                    traceId, contrato.IdEmpleado, contrato.IdCargo, contrato.FechaInicio,
                    contrato.FechaFin, contrato.Salario);
                return Problem(
                    title: "Error del servidor al guardar el contrato.",
                    detail: $"No fue posible persistir el contrato. Referencia: {traceId}",
                    statusCode: StatusCodes.Status500InternalServerError);
            }


            return CreatedAtAction(
                nameof(GetContrato),
                new { id = nuevoContrato.IdContrato },
                nuevoContrato
            );
        }


        // ==========================================
        // PUT: api/Contratos/5
        // Modificar contrato
        // ==========================================

        [HttpPut("{id}")]
        [Authorize(Policy = ApiPermissions.ContratosGestionar)]
        public async Task<ActionResult> EditarContrato(
            int id,
            Contrato contrato)
        {
            var contratoExistente = await _context.Contratos
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contratoExistente == null)
            {
                return NotFound(new
                {
                    mensaje = "El contrato no existe."
                });
            }


            // ==========================================
            // VERIFICAR EMPLEADO
            // ==========================================

            var empleadoExiste = await _context.Empleados
                .AnyAsync(e => e.IdEmpleado == contrato.IdEmpleado);

            if (!empleadoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El empleado seleccionado no existe."
                });
            }


            // ==========================================
            // VERIFICAR CARGO
            // ==========================================

            var cargoExiste = await _context.Cargos
                .AnyAsync(c => c.IdCargo == contrato.IdCargo);

            if (!cargoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El cargo seleccionado no existe."
                });
            }


            // ==========================================
            // ACTUALIZAR
            // ==========================================

            contratoExistente.IdEmpleado =
                contrato.IdEmpleado;

            contratoExistente.IdCargo =
                contrato.IdCargo;

            contratoExistente.FechaInicio =
                contrato.FechaInicio;

            contratoExistente.FechaFin =
                contrato.FechaFin;

            contratoExistente.PeriodoPruebaMeses =
                contrato.PeriodoPruebaMeses;

            contratoExistente.Salario =
                contrato.Salario;

            contratoExistente.TipoContrato =
                contrato.TipoContrato;

            contratoExistente.Jornada =
                contrato.Jornada;

            contratoExistente.Estado =
                contrato.Estado;

            contratoExistente.FechaFirma =
                contrato.FechaFirma;

            contratoExistente.Observaciones =
                contrato.Observaciones;


            await _context.SaveChangesAsync();


            return Ok(new
            {
                mensaje = "Contrato actualizado correctamente.",
                contrato = contratoExistente
            });
        }


        // ==========================================
        // DELETE: api/Contratos/5
        // Eliminar contrato
        // ==========================================

        [HttpDelete("{id}")]
        [Authorize(Policy = ApiPermissions.ContratosGestionar)]
        public async Task<ActionResult> EliminarContrato(int id)
        {
            var contrato = await _context.Contratos
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null)
            {
                return NotFound(new
                {
                    mensaje = "El contrato no existe."
                });
            }


            _context.Contratos.Remove(contrato);

            await _context.SaveChangesAsync();


            return Ok(new
            {
                mensaje = "Contrato eliminado correctamente."
            });
        }
    }
}
