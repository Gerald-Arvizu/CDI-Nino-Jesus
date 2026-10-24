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
        // ==========================================
// SOLICITUDES DE EMPLEO - LISTAR Y FILTRAR
// ==========================================
public async Task<IActionResult> Solicitudes(
            string? filtro = "Todas",
            int? cargo = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            var client =
                _httpClientFactory.CreateClient("API");

            try
            {
                var solicitudes =
                    await client.GetFromJsonAsync<
                        List<SolicitudEmpleoViewModel>
                    >(
                        "api/SolicitudesEmpleo"
                    )
                    ?? new List<SolicitudEmpleoViewModel>();

                var cargos =
                    await client.GetFromJsonAsync<
                        List<CargoViewModel>
                    >(
                        "api/SolicitudesEmpleo/cargos"
                    )
                    ?? new List<CargoViewModel>();

                if (filtro == "Pendientes")
                {
                    solicitudes = solicitudes
                        .Where(s => s.EstadoSolicitud == "Pendiente")
                        .ToList();
                }
                else if (filtro == "Aprobadas")
                {
                    solicitudes = solicitudes
                        .Where(s => s.EstadoSolicitud == "Aprobada")
                        .ToList();
                }
                else if (filtro == "Rechazadas")
                {
                    solicitudes = solicitudes
                        .Where(s => s.EstadoSolicitud == "Rechazada")
                        .ToList();
                }

                if (cargo.HasValue && cargo.Value > 0)
                {
                    solicitudes = solicitudes
                        .Where(s => s.IdCargo == cargo.Value)
                        .ToList();
                }

                if (fechaDesde.HasValue)
                {
                    var inicio = DateOnly.FromDateTime(fechaDesde.Value);
                    solicitudes = solicitudes
                        .Where(s => s.FechaSolicitud >= inicio)
                        .ToList();
                }

                if (fechaHasta.HasValue)
                {
                    var fin = DateOnly.FromDateTime(fechaHasta.Value);
                    solicitudes = solicitudes
                        .Where(s => s.FechaSolicitud <= fin)
                        .ToList();
                }

                ViewBag.Filtro = filtro;
                ViewBag.CargoSeleccionado = cargo;
                ViewBag.Cargos = cargos;
                ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
                ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

                return View(solicitudes);
            }
            catch (Exception)
            {
                ViewBag.Filtro = filtro;
                ViewBag.CargoSeleccionado = cargo;
                ViewBag.Cargos = new List<CargoViewModel>();
                ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
                ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

                return View(new List<SolicitudEmpleoViewModel>());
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

        var cargos =
            await client.GetFromJsonAsync<
                List<CargoViewModel>
            >(
                "api/SolicitudesEmpleo/cargos"
            );

        cargos ??=
            new List<CargoViewModel>();


        var modelo =
            new NuevaSolicitudViewModel
            {
                FechaSolicitud =
                    solicitud.FechaSolicitud,

                NombresApellidos =
                    solicitud.NombresApellidos,

                // ==========================================
                // DATOS DE CONTACTO
                // ==========================================

                Cedula =
                    solicitud.Cedula,

                Telefono =
                    solicitud.Telefono,

                Correo =
                    solicitud.Correo,

                // ==========================================

                LugarNacimiento =
                    solicitud.LugarNacimiento,

                FechaNacimiento =
                    solicitud.FechaNacimiento,

                Direccion =
                    solicitud.Direccion,

                EstadoCivil =
                    solicitud.EstadoCivil,

                ProfesionOficio =
                    solicitud.ProfesionOficio,

                NombreConyuge =
                    solicitud.NombreConyuge,

                OcupacionConyuge =
                    solicitud.OcupacionConyuge,

                LugarTrabajoConyuge =
                    solicitud.LugarTrabajoConyuge,

                IdCargo =
                    solicitud.IdCargo,

                EstadoSolicitud =
                    solicitud.EstadoSolicitud,

                Observaciones =
                    solicitud.Observaciones,

                Cargos =
                    cargos
            };


        ViewBag.IdSolicitud = id;

        return View(
            "EditarSolicitud",
            modelo
        );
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
                var client =
                    _httpClientFactory.CreateClient("API");

                modelo.Cargos =
                    await client.GetFromJsonAsync<
                        List<CargoViewModel>
                    >(
                        "api/SolicitudesEmpleo/cargos"
                    )
                    ?? new List<CargoViewModel>();

                ViewBag.IdSolicitud = id;

                return View(modelo);
            }

            var apiClient =
                _httpClientFactory.CreateClient("API");

            var respuesta =
                await apiClient.PutAsJsonAsync(
                    $"api/SolicitudesEmpleo/{id}",
                    modelo
                );

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    nameof(Solicitudes)
                );
            }

            var detalle =
                await respuesta.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                $"No se pudo actualizar la solicitud. Código: {(int)respuesta.StatusCode}. Detalle: {detalle}"
            );

            modelo.Cargos =
                await apiClient.GetFromJsonAsync<
                    List<CargoViewModel>
                >(
                    "api/SolicitudesEmpleo/cargos"
                )
                ?? new List<CargoViewModel>();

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
            var client =
                _httpClientFactory.CreateClient("API");

            try
            {
                var response =
                    await client.DeleteAsync(
                        $"api/SolicitudesEmpleo/{id}"
                    );

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(
                        nameof(Solicitudes)
                    );
                }

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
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
// EMPLEADOS - LISTAR
// ==========================================
public async Task<IActionResult> Empleados(
    string? filtro = "Todos",
    int? cargo = null)
{
    var client =
        _httpClientFactory.CreateClient("API");

    try
    {
        // ==========================================
        // OBTENER EMPLEADOS
        // ==========================================

        var empleados =
            await client.GetFromJsonAsync<
                List<EmpleadoViewModel>
            >(
                "api/Empleados"
            )
            ?? new List<EmpleadoViewModel>();


        // ==========================================
        // OBTENER CARGOS
        // ==========================================

                var cargos =
                await client.GetFromJsonAsync<
                    List<CargoViewModel>
                >(
                    "api/SolicitudesEmpleo/cargos"
                );

            if (cargos == null)
            {
                cargos = new List<CargoViewModel>();
            }

        // ==========================================
        // FILTRO POR ESTADO
        // ==========================================

        if (filtro == "Activos")
        {
            empleados =
                empleados
                    .Where(e => e.Estado == "Activo")
                    .ToList();
        }
        else if (filtro == "Baja")
        {
            empleados =
                empleados
                    .Where(e => e.Estado == "Baja")
                    .ToList();
        }


        // ==========================================
        // FILTRO POR CARGO
        // ==========================================

        if (cargo.HasValue && cargo.Value > 0)
        {
            empleados =
                empleados
                    .Where(e => e.IdCargo == cargo.Value)
                    .ToList();
        }


        // ==========================================
        // ENVIAR DATOS A LA VISTA
        // ==========================================

        ViewBag.Filtro = filtro;

        ViewBag.CargoSeleccionado = cargo;

        ViewBag.Cargos = cargos;


        return View(empleados);
    }
    catch (Exception)
    {
        ViewBag.Filtro = filtro;

        ViewBag.CargoSeleccionado = cargo;

        ViewBag.Cargos =
            new List<CargoViewModel>();

        return View(
            new List<EmpleadoViewModel>()
        );
    }
}

 
// ==========================================
// NUEVO EMPLEADO - MOSTRAR FORMULARIO
// ==========================================
        [HttpGet]
        public async Task<IActionResult> NuevoEmpleado()
        {
            var client =
                _httpClientFactory.CreateClient("API");

            try
            {
                // Obtener solicitudes aprobadas
                // que todavía no tienen empleado
                var solicitudes =
                    await client.GetFromJsonAsync<
                        List<SolicitudEmpleoViewModel>
                    >(
                        "api/Empleados/solicitudes-disponibles"
                    );

                solicitudes ??=
                    new List<SolicitudEmpleoViewModel>();


                // Obtener cargos
                var cargos =
                    await client.GetFromJsonAsync<
                        List<CargoViewModel>
                    >(
                        "api/SolicitudesEmpleo/cargos"
                    );

                cargos ??=
                    new List<CargoViewModel>();


                var modelo =
                    new NuevaEmpleadoViewModel
                    {
                        Solicitudes = solicitudes,
                        Cargos = cargos,

                        FechaIngreso =
                            DateOnly.FromDateTime(
                                DateTime.Today
                            ),

                        Estado = "Activo"
                    };


                return View(modelo);
            }
            catch (Exception)
            {
                return View(
                    new NuevaEmpleadoViewModel
                    {
                        Solicitudes =
                            new List<SolicitudEmpleoViewModel>(),

                        Cargos =
                            new List<CargoViewModel>(),

                        FechaIngreso =
                            DateOnly.FromDateTime(
                                DateTime.Today
                            ),

                        Estado = "Activo"
                    }
                );
            }
        }

// ==========================================
// NUEVO EMPLEADO - GUARDAR
// ==========================================
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> NuevoEmpleado(
    NuevaEmpleadoViewModel modelo)
{
    // ==========================================
    // VALIDACIONES
    // ==========================================

    if (modelo.IdSolicitud == null)
    {
        ModelState.AddModelError(
            "IdSolicitud",
            "Debe seleccionar una solicitud de empleo."
        );
    }

    if (modelo.IdCargo <= 0)
    {
        ModelState.AddModelError(
            "IdCargo",
            "Debe seleccionar un cargo."
        );
    }

    if (modelo.FechaNacimiento == null)
    {
        ModelState.AddModelError(
            "FechaNacimiento",
            "Debe indicar la fecha de nacimiento."
        );
    }

    if (modelo.FechaIngreso == null)
    {
        ModelState.AddModelError(
            "FechaIngreso",
            "Debe indicar la fecha de ingreso."
        );
    }


    // ==========================================
    // SI HAY ERRORES
    // ==========================================

    if (!ModelState.IsValid)
    {
        var client =
            _httpClientFactory.CreateClient("API");

        try
        {
            modelo.Solicitudes =
                await client.GetFromJsonAsync<
                    List<SolicitudEmpleoViewModel>
                >(
                    "api/Empleados/solicitudes-disponibles"
                )
                ?? new List<SolicitudEmpleoViewModel>();


            modelo.Cargos =
                await client.GetFromJsonAsync<
                    List<CargoViewModel>
                >(
                    "api/SolicitudesEmpleo/cargos"
                )
                ?? new List<CargoViewModel>();
        }
        catch
        {
            modelo.Solicitudes =
                new List<SolicitudEmpleoViewModel>();

            modelo.Cargos =
                new List<CargoViewModel>();
        }

        return View(modelo);
    }


    // ==========================================
    // ENVIAR EMPLEADO A LA API
    // ==========================================

    var apiClient =
        _httpClientFactory.CreateClient("API");

    try
    {
        var respuesta =
            await apiClient.PostAsJsonAsync(
                "api/Empleados",
                modelo
            );


        // ==========================================
        // EMPLEADO GUARDADO CORRECTAMENTE
        // ==========================================

        if (respuesta.IsSuccessStatusCode)
        {
            return RedirectToAction(
                nameof(Empleados)
            );
        }


        // ==========================================
        // ERROR DEVUELTO POR LA API
        // ==========================================

        var detalle =
            await respuesta.Content.ReadAsStringAsync();

        ModelState.AddModelError(
            "",
            $"No se pudo registrar el empleado. " +
            $"Código: {(int)respuesta.StatusCode}. " +
            $"Detalle: {detalle}"
        );
    }
    catch (Exception ex)
    {
        ModelState.AddModelError(
            "",
            $"Error al comunicarse con la API: {ex.Message}"
        );
    }


    // ==========================================
    // RECARGAR LISTAS
    // ==========================================

    try
    {
        modelo.Solicitudes =
            await apiClient.GetFromJsonAsync<
                List<SolicitudEmpleoViewModel>
            >(
                "api/Empleados/solicitudes-disponibles"
            )
            ?? new List<SolicitudEmpleoViewModel>();


        modelo.Cargos =
            await apiClient.GetFromJsonAsync<
                List<CargoViewModel>
            >(
                "api/SolicitudesEmpleo/cargos"
            )
            ?? new List<CargoViewModel>();
    }
    catch
    {
        modelo.Solicitudes =
            new List<SolicitudEmpleoViewModel>();

        modelo.Cargos =
            new List<CargoViewModel>();
    }


    return View(modelo);
}   
        
// ==========================================
// VER EMPLEADO
// ==========================================
    [HttpGet]
    public async Task<IActionResult> VerEmpleado(int id)
    {
        var client =
            _httpClientFactory.CreateClient("API");

        try
        {
            var empleado =
                await client.GetFromJsonAsync<EmpleadoViewModel>(
                    $"api/Empleados/{id}"
                );

            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }
        catch (Exception)
        {
            return NotFound();
        }
    }

// ==========================================
// DAR DE BAJA EMPLEADO
// ==========================================
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DarDeBajaEmpleado(int id)
{
    var client =
        _httpClientFactory.CreateClient("API");

    try
    {
        var respuesta =
            await client.PutAsync(
                $"api/Empleados/{id}/dar-de-baja",
                null
            );

        if (respuesta.IsSuccessStatusCode)
        {
            return RedirectToAction(
                nameof(Empleados)
            );
        }

        return BadRequest();
    }
    catch (Exception)
    {
        return BadRequest();
    }
}
// ==========================================
// EDITAR EMPLEADO - MOSTRAR FORMULARIO
// ==========================================
[HttpGet]
public async Task<IActionResult> EditarEmpleado(int id)
{
    var client =
        _httpClientFactory.CreateClient("API");

    try
    {
        // ==========================================
        // OBTENER EMPLEADO
        // ==========================================

        var empleado =
            await client.GetFromJsonAsync<EmpleadoViewModel>(
                $"api/Empleados/{id}"
            );

        if (empleado == null)
        {
            return NotFound();
        }


        // ==========================================
        // OBTENER SOLICITUDES DISPONIBLES
        // ==========================================

        var solicitudes =
            await client.GetFromJsonAsync<
                List<SolicitudEmpleoViewModel>
            >(
                "api/Empleados/solicitudes-disponibles"
            )
            ?? new List<SolicitudEmpleoViewModel>();


        // ==========================================
        // AGREGAR LA SOLICITUD ACTUAL DEL EMPLEADO
        // ==========================================

        if (empleado.IdSolicitud.HasValue)
        {
            try
            {
                var solicitudActual =
                    await client.GetFromJsonAsync<
                        SolicitudEmpleoViewModel
                    >(
                        $"api/SolicitudesEmpleo/{empleado.IdSolicitud.Value}"
                    );

                if (solicitudActual != null)
                {
                    var yaExiste =
                        solicitudes.Any(
                            s => s.IdSolicitud ==
                                 solicitudActual.IdSolicitud
                        );

                    if (!yaExiste)
                    {
                        solicitudes.Add(
                            solicitudActual
                        );
                    }
                }
            }
            catch
            {
                // Si no se puede obtener la solicitud,
                // continuamos con las disponibles.
            }
        }


        // ==========================================
        // OBTENER CARGOS
        // ==========================================

        var cargos =
            await client.GetFromJsonAsync<
                List<CargoViewModel>
            >(
                "api/SolicitudesEmpleo/cargos"
            )
            ?? new List<CargoViewModel>();


        // ==========================================
        // CREAR MODELO PARA LA VISTA
        // ==========================================

        var modelo =
            new NuevaEmpleadoViewModel
            {
                IdSolicitud =
                    empleado.IdSolicitud,

                IdCargo =
                    empleado.IdCargo,

                Nombres =
                    empleado.Nombres,

                Apellidos =
                    empleado.Apellidos,

                Cedula =
                    empleado.Cedula,

                FechaNacimiento =
                    empleado.FechaNacimiento,

                Telefono =
                    empleado.Telefono,

                Correo =
                    empleado.Correo,

                Direccion =
                    empleado.Direccion,

                FechaIngreso =
                    empleado.FechaIngreso,

                Estado =
                    empleado.Estado,

                Observaciones =
                    empleado.Observaciones,

                Solicitudes =
                    solicitudes,

                Cargos =
                    cargos
            };


        // ==========================================
        // ENVIAR ID DEL EMPLEADO A LA VISTA
        // ==========================================

        ViewBag.IdEmpleado = id;


        return View(
            "EditarEmpleado",
            modelo
        );
    }
    catch (Exception)
    {
        return NotFound();
    }
}
// ==========================================
// EDITAR EMPLEADO - GUARDAR CAMBIOS
// ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarEmpleado(
        int id,
        NuevaEmpleadoViewModel modelo)
    {
        var apiClient =
            _httpClientFactory.CreateClient("API");

        // ==========================================
        // OBTENER EL EMPLEADO ACTUAL
        // ==========================================

        EmpleadoViewModel? empleadoActual = null;

        try
        {
            empleadoActual =
                await apiClient.GetFromJsonAsync<EmpleadoViewModel>(
                    $"api/Empleados/{id}"
                );
        }
        catch
        {
            return NotFound();
        }

        if (empleadoActual == null)
        {
            return NotFound();
        }


        // ==========================================
        // CONSERVAR SOLICITUD ACTUAL
        // ==========================================

        if (modelo.IdSolicitud == null)
        {
            modelo.IdSolicitud =
                empleadoActual.IdSolicitud;
        }


        // ==========================================
        // CONSERVAR CARGO ACTUAL SI NO VIENE
        // ==========================================

        if (modelo.IdCargo <= 0)
        {
            modelo.IdCargo =
                empleadoActual.IdCargo;
        }


        // ==========================================
        // VALIDACIONES
        // ==========================================

        if (modelo.IdSolicitud == null)
        {
            ModelState.AddModelError(
                "IdSolicitud",
                "El empleado debe tener una solicitud de empleo."
            );
        }

        if (modelo.IdCargo <= 0)
        {
            ModelState.AddModelError(
                "IdCargo",
                "Debe seleccionar un cargo."
            );
        }

        if (modelo.FechaNacimiento == null)
        {
            ModelState.AddModelError(
                "FechaNacimiento",
                "Debe indicar la fecha de nacimiento."
            );
        }

        if (modelo.FechaIngreso == null)
        {
            ModelState.AddModelError(
                "FechaIngreso",
                "Debe indicar la fecha de ingreso."
            );
        }


        // ==========================================
        // SI HAY ERRORES
        // ==========================================

        if (!ModelState.IsValid)
        {
            try
            {
                modelo.Solicitudes =
                    await apiClient.GetFromJsonAsync<
                        List<SolicitudEmpleoViewModel>
                    >(
                        "api/Empleados/solicitudes-disponibles"
                    )
                    ?? new List<SolicitudEmpleoViewModel>();


                // ==========================================
                // AGREGAR LA SOLICITUD ACTUAL
                // ==========================================

                if (empleadoActual.IdSolicitud.HasValue)
                {
                    var solicitudActual =
                        await apiClient.GetFromJsonAsync<
                            SolicitudEmpleoViewModel
                        >(
                            $"api/SolicitudesEmpleo/{empleadoActual.IdSolicitud.Value}"
                        );

                    if (solicitudActual != null &&
                        !modelo.Solicitudes.Any(
                            s => s.IdSolicitud ==
                                solicitudActual.IdSolicitud))
                    {
                        modelo.Solicitudes.Add(
                            solicitudActual
                        );
                    }
                }


                modelo.Cargos =
                    await apiClient.GetFromJsonAsync<
                        List<CargoViewModel>
                    >(
                        "api/SolicitudesEmpleo/cargos"
                    )
                    ?? new List<CargoViewModel>();
            }
            catch
            {
                modelo.Solicitudes =
                    new List<SolicitudEmpleoViewModel>();

                modelo.Cargos =
                    new List<CargoViewModel>();
            }

            ViewBag.IdEmpleado = id;

            return View(
                "EditarEmpleado",
                modelo
            );
        }


        // ==========================================
        // ENVIAR CAMBIOS A LA API
        // ==========================================

        try
        {
            var respuesta =
                await apiClient.PutAsJsonAsync(
                    $"api/Empleados/{id}",
                    modelo
                );


            // ==========================================
            // ACTUALIZADO CORRECTAMENTE
            // ==========================================

            if (respuesta.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    nameof(Empleados)
                );
            }


            // ==========================================
            // ERROR DE LA API
            // ==========================================

            var detalle =
                await respuesta.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                $"No se pudo actualizar el empleado. " +
                $"Código: {(int)respuesta.StatusCode}. " +
                $"Detalle: {detalle}"
            );
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(
                "",
                $"Error al comunicarse con la API: {ex.Message}"
            );
        }


        // ==========================================
        // RECARGAR LISTAS
        // ==========================================

        try
        {
            modelo.Solicitudes =
                await apiClient.GetFromJsonAsync<
                    List<SolicitudEmpleoViewModel>
                >(
                    "api/Empleados/solicitudes-disponibles"
                )
                ?? new List<SolicitudEmpleoViewModel>();


            // ==========================================
            // AGREGAR LA SOLICITUD ACTUAL
            // ==========================================

            if (empleadoActual.IdSolicitud.HasValue)
            {
                var solicitudActual =
                    await apiClient.GetFromJsonAsync<
                        SolicitudEmpleoViewModel
                    >(
                        $"api/SolicitudesEmpleo/{empleadoActual.IdSolicitud.Value}"
                    );

                if (solicitudActual != null &&
                    !modelo.Solicitudes.Any(
                        s => s.IdSolicitud ==
                            solicitudActual.IdSolicitud))
                {
                    modelo.Solicitudes.Add(
                        solicitudActual
                    );
                }
            }


            modelo.Cargos =
                await apiClient.GetFromJsonAsync<
                    List<CargoViewModel>
                >(
                    "api/SolicitudesEmpleo/cargos"
                )
                ?? new List<CargoViewModel>();
        }
        catch
        {
            modelo.Solicitudes =
                new List<SolicitudEmpleoViewModel>();

            modelo.Cargos =
                new List<CargoViewModel>();
        }


        ViewBag.IdEmpleado = id;

        return View(
            "EditarEmpleado",
            modelo
        );
    }

    // ==========================================
// ELIMINAR EMPLEADO
// ==========================================
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EliminarEmpleado(int id)
{
    var client =
        _httpClientFactory.CreateClient("API");

    try
    {
        var respuesta =
            await client.DeleteAsync(
                $"api/Empleados/{id}"
            );

        // ==========================================
        // ELIMINADO CORRECTAMENTE
        // ==========================================

        if (respuesta.IsSuccessStatusCode)
        {
            return RedirectToAction(
                nameof(Empleados)
            );
        }

        // ==========================================
        // NO ENCONTRADO
        // ==========================================

        if (respuesta.StatusCode ==
            System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        // ==========================================
        // OTRO ERROR
        // ==========================================

        var detalle =
            await respuesta.Content.ReadAsStringAsync();

        TempData["Error"] =
            $"No se pudo eliminar el empleado. " +
            $"Código: {(int)respuesta.StatusCode}. " +
            $"Detalle: {detalle}";

        return RedirectToAction(
            nameof(Empleados)
        );
    }
    catch (Exception ex)
    {
        TempData["Error"] =
            $"Error al comunicarse con la API: {ex.Message}";

        return RedirectToAction(
            nameof(Empleados)
        );
    }
}
        
    // ==========================================
    // CONTRATOS - LISTAR
    // ==========================================
    public async Task<IActionResult> Contratos()
    {
        var client =
            _httpClientFactory.CreateClient("API");

        var response = await client.GetAsync("api/Contratos");
        response.EnsureSuccessStatusCode();
        var contratos = await response.Content.ReadFromJsonAsync<List<ContratoViewModel>>();
        return View(contratos ?? new List<ContratoViewModel>());
    }

    // ==========================================
    // NUEVO CONTRATO - MOSTRAR FORMULARIO
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> NuevoContrato()
    {
        var client =
            _httpClientFactory.CreateClient("API");

        try
        {
            // ==========================================
            // OBTENER EMPLEADOS ACTIVOS
            // ==========================================

            var empleados =
                await client.GetFromJsonAsync<
                    List<EmpleadoViewModel>
                >(
                    "api/Contratos/empleados"
                )
                ?? new List<EmpleadoViewModel>();


            // ==========================================
            // OBTENER CARGOS ACTIVOS
            // ==========================================

            var cargos =
                await client.GetFromJsonAsync<
                    List<CargoViewModel>
                >(
                    "api/Contratos/cargos"
                )
                ?? new List<CargoViewModel>();


            // ==========================================
            // ENVIAR DATOS A LA VISTA
            // ==========================================

            ViewBag.Empleados = empleados;

            ViewBag.Cargos = cargos;


            return View();
        }
        catch (Exception)
        {
            ViewBag.Empleados =
                new List<EmpleadoViewModel>();

            ViewBag.Cargos =
                new List<CargoViewModel>();

            return View();
        }
    }

// ==========================================
// NUEVO CONTRATO - GUARDAR
// ==========================================
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> NuevoContrato(
    ContratoViewModel contrato)
{
    var client =
        _httpClientFactory.CreateClient("API");

    try
    {
        // ==========================================
        // ENVIAR CONTRATO A LA API
        // ==========================================

        var response =
            await client.PostAsJsonAsync(
                "api/Contratos",
                contrato
            );


        // ==========================================
        // LEER RESPUESTA DE LA API
        // ==========================================

        var respuestaApi =
            await response.Content.ReadAsStringAsync();


        // ==========================================
        // CONTRATO GUARDADO CORRECTAMENTE
        // ==========================================

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(
                nameof(Contratos)
            );
        }


        // ==========================================
        // MOSTRAR ERROR DE LA API
        // ==========================================

        ModelState.AddModelError(string.Empty, $"No se pudo guardar el contrato (HTTP {(int)response.StatusCode}): {ExtraerMensajeApi(respuestaApi)}");
    }
    catch (Exception ex)
    {
        // ==========================================
        // ERROR DE COMUNICACIÓN
        // ==========================================

        ModelState.AddModelError(string.Empty, $"No se pudo comunicar con la API para guardar el contrato: {ex.Message}");
    }


    // ==========================================
    // RECARGAR EMPLEADOS
    // ==========================================

    try
    {
        var empleados =
            await client.GetFromJsonAsync<
                List<EmpleadoViewModel>
            >(
                "api/Contratos/empleados"
            )
            ?? new List<EmpleadoViewModel>();


        // ==========================================
        // RECARGAR CARGOS
        // ==========================================

        var cargos =
            await client.GetFromJsonAsync<
                List<CargoViewModel>
            >(
                "api/Contratos/cargos"
            )
            ?? new List<CargoViewModel>();


        ViewBag.Empleados = empleados;

        ViewBag.Cargos = cargos;
    }
    catch (Exception)
    {
        ViewBag.Empleados =
            new List<EmpleadoViewModel>();

        ViewBag.Cargos =
            new List<CargoViewModel>();
    }


    // ==========================================
    // REGRESAR AL FORMULARIO
    // ==========================================

    return View(contrato);
}
private static string ExtraerMensajeApi(string contenido)
{
    if (string.IsNullOrWhiteSpace(contenido)) return "La API no devolvió detalles.";
    try
    {
        using var json = System.Text.Json.JsonDocument.Parse(contenido);
        if (json.RootElement.TryGetProperty("errors", out var errores) && errores.ValueKind == System.Text.Json.JsonValueKind.Object)
        {
            var detalles = errores.EnumerateObject()
                .SelectMany(campo => campo.Value.ValueKind == System.Text.Json.JsonValueKind.Array
                    ? campo.Value.EnumerateArray().Select(error => $"{campo.Name}: {error.GetString()}")
                    : Enumerable.Empty<string>());
            var textoErrores = string.Join("; ", detalles);
            if (!string.IsNullOrWhiteSpace(textoErrores)) return textoErrores;
        }
        foreach (var clave in new[] { "mensaje", "message", "detail", "title" })
            if (json.RootElement.TryGetProperty(clave, out var valor) && valor.ValueKind == System.Text.Json.JsonValueKind.String)
                return valor.GetString() ?? contenido;
    }
    catch (System.Text.Json.JsonException) { }
    return contenido;
}
}
}
