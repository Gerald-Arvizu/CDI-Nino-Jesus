using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;

namespace WEB_CDI_NINO_JESUS.Controllers
{
    public class PersonalController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PersonalController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // ==========================================
        // PÁGINA PRINCIPAL DE PERSONAL
        // ==========================================
        public IActionResult Index()
        {
            return View();
        }


        // ==========================================
        // SOLICITUDES DE EMPLEO - LISTAR
        // ==========================================
        public async Task<IActionResult> Solicitudes()
        {
            var client = _httpClientFactory.CreateClient("API");

            try
            {
                var solicitudes =
                    await client.GetFromJsonAsync<
                        List<SolicitudEmpleoViewModel>
                    >("api/SolicitudesEmpleo");

                solicitudes ??=
                    new List<SolicitudEmpleoViewModel>();

                return View(solicitudes);
            }
            catch (Exception)
            {
                return View(
                    new List<SolicitudEmpleoViewModel>()
                );
            }
        }


        // ==========================================
        // NUEVA SOLICITUD - MOSTRAR FORMULARIO
        // ==========================================
        public async Task<IActionResult> NuevaSolicitud()
        {
            var client = _httpClientFactory.CreateClient("API");

            var cargos =
                await client.GetFromJsonAsync<
                    List<CargoViewModel>
                >("api/SolicitudesEmpleo/cargos");

            cargos ??=
                new List<CargoViewModel>();

            var modelo = new NuevaSolicitudViewModel
            {
                FechaSolicitud =
                    DateOnly.FromDateTime(DateTime.Today),

                EstadoSolicitud = "Pendiente",

                Cargos = cargos
            };

            return View(modelo);
        }


        // ==========================================
        // NUEVA SOLICITUD - GUARDAR
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> NuevaSolicitud(
            NuevaSolicitudViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                var client =
                    _httpClientFactory.CreateClient("API");

                modelo.Cargos =
                    await client.GetFromJsonAsync<
                        List<CargoViewModel>
                    >("api/SolicitudesEmpleo/cargos")
                    ?? new List<CargoViewModel>();

                return View(modelo);
            }

            var apiClient =
                _httpClientFactory.CreateClient("API");

            var respuesta =
                await apiClient.PostAsJsonAsync(
                    "api/SolicitudesEmpleo",
                    modelo
                );

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    nameof(Solicitudes)
                );
            }

            ModelState.AddModelError(
                "",
                "No se pudo registrar la solicitud."
            );

            return View(modelo);
        }


        // ==========================================
        // VER SOLICITUD
        // ==========================================
        public async Task<IActionResult> VerSolicitud(int id)
        {
            var client =
                _httpClientFactory.CreateClient("API");

            try
            {
                var solicitud =
                    await client.GetFromJsonAsync<
                        SolicitudEmpleoViewModel
                    >(
                        $"api/SolicitudesEmpleo/{id}"
                    );

                if (solicitud == null)
                {
                    return NotFound();
                }

                return View(solicitud);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // ==========================================
// EDITAR SOLICITUD - MOSTRAR FORMULARIO
// ==========================================
    [HttpGet]
  public async Task<IActionResult> EditarSolicitud(int id)
{
    var client = _httpClientFactory.CreateClient("API");

    try
    {
        var solicitud = await client.GetFromJsonAsync<SolicitudEmpleoViewModel>(
            $"api/SolicitudesEmpleo/{id}"
        );

        if (solicitud == null)
        {
            return NotFound();
        }

        var cargos = await client.GetFromJsonAsync<List<CargoViewModel>>(
            "api/SolicitudesEmpleo/cargos"
        );

        cargos ??= new List<CargoViewModel>();

        var modelo = new NuevaSolicitudViewModel
        {
            FechaSolicitud = solicitud.FechaSolicitud,
            NombresApellidos = solicitud.NombresApellidos,
            LugarNacimiento = solicitud.LugarNacimiento,
            FechaNacimiento = solicitud.FechaNacimiento,
            Direccion = solicitud.Direccion,
            EstadoCivil = solicitud.EstadoCivil,
            ProfesionOficio = solicitud.ProfesionOficio,
            NombreConyuge = solicitud.NombreConyuge,
            OcupacionConyuge = solicitud.OcupacionConyuge,
            LugarTrabajoConyuge = solicitud.LugarTrabajoConyuge,
            IdCargo = solicitud.IdCargo,
            EstadoSolicitud = solicitud.EstadoSolicitud,
            Observaciones = solicitud.Observaciones,
            Cargos = cargos
        };

        ViewBag.IdSolicitud = id;

        return View("EditarSolicitud", modelo);
    }
    catch (Exception)
    {
        return NotFound();
    }
}


// ==========================================
// EDITAR SOLICITUD - GUARDAR CAMBIOS
// ==========================================
        [HttpPost]
        public async Task<IActionResult> EditarSolicitud(
            int id,
            NuevaSolicitudViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("API");

                modelo.Cargos = await client.GetFromJsonAsync<List<CargoViewModel>>(
                    "api/SolicitudesEmpleo/cargos"
                ) ?? new List<CargoViewModel>();

                ViewBag.IdSolicitud = id;

                return View(modelo);
            }

            var apiClient = _httpClientFactory.CreateClient("API");

            var respuesta = await apiClient.PutAsJsonAsync(
                $"api/SolicitudesEmpleo/{id}",
                modelo
            );

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Solicitudes));
            }

            var detalle = await respuesta.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                $"No se pudo actualizar la solicitud. Código: {(int)respuesta.StatusCode}. Detalle: {detalle}"
            );

            // Volver a cargar cargos
            modelo.Cargos = await apiClient.GetFromJsonAsync<List<CargoViewModel>>(
                "api/SolicitudesEmpleo/cargos"
            ) ?? new List<CargoViewModel>();

            ViewBag.IdSolicitud = id;

            return View(modelo);
        }

// ==========================================
// POST: Eliminar solicitud de empleo
// ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarSolicitud(int id)
    {
        var client = _httpClientFactory.CreateClient("API");

        try
        {
            var response = await client.DeleteAsync(
                $"api/SolicitudesEmpleo/{id}"
            );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Solicitudes));
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return BadRequest();
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

        // ==========================================
        // EMPLEADOS
        // ==========================================
        public IActionResult Empleados()
        {
            return View();
        }


        // ==========================================
        // CONTRATOS
        // ==========================================
        public IActionResult Contratos()
        {
            return View();
        }
    }
}