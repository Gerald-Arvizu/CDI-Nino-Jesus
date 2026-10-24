using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratosController : ControllerBase
    {
        private readonly CdiPersonalContext _context;

        public ContratosController(CdiPersonalContext context)
        {
            _context = context;
        }


        // ==========================================
        // GET: api/Contratos
        // Obtener todos los contratos
        // ==========================================

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetContratos()
        {
            var contratos = await _context.Contratos
                .Include(c => c.IdEmpleadoNavigation)
                .Include(c => c.IdCargoNavigation)
                .ToListAsync();

            return Ok(contratos);
        }


        // ==========================================
        // GET: api/Contratos/5
        // Obtener un contrato por ID
        // ==========================================

        [HttpGet("{id}")]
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
        public async Task<ActionResult> CrearContrato(Contrato contrato)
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

            await _context.SaveChangesAsync();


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
