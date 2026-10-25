using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers
{
    public class PersonalController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<PersonalController> _logger;

        public PersonalController(
            IHttpClientFactory httpClientFactory,
            ILogger<PersonalController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        private async Task CargarCargosFormularioAsync(HttpClient client, NuevaSolicitudViewModel modelo)
        {
            try
            {
                using var response = await client.GetAsync("api/SolicitudesEmpleo/cargos");
                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(
                        response,
                        "No se pudieron cargar los cargos disponibles."));
                    modelo.Cargos = [];
                    return;
                }

                modelo.Cargos = await response.Content.ReadFromJsonAsync<List<CargoViewModel>>() ?? [];
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(exception, "No se pudo cargar el catálogo de cargos para solicitudes de empleo.");
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el catálogo de cargos.");
                modelo.Cargos = [];
            }
        }

        private static object CrearSolicitudPayload(NuevaSolicitudViewModel modelo) => new
        {
            modelo.FechaSolicitud,
            modelo.NombresApellidos,
            modelo.LugarNacimiento,
            modelo.FechaNacimiento,
            modelo.Direccion,
            modelo.Cedula,
            modelo.Telefono,
            modelo.Correo,
            modelo.EstadoCivil,
            modelo.ProfesionOficio,
            modelo.NombreConyuge,
            modelo.OcupacionConyuge,
            modelo.LugarTrabajoConyuge,
            modelo.IdCargo,
            modelo.EstadoSolicitud,
            modelo.Observaciones
        };

        // ==========================================
        // PÁGINA PRINCIPAL DE PERSONAL
        // ==========================================
        [Authorize(Policy = WebPermissions.PersonalAccess)]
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
[Authorize(Policy = WebPermissions.SolicitudesEmpleoVer)]
public async Task<IActionResult> Solicitudes(
            string? filtro = "Todas",
            int? cargo = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            string? busqueda = null)
        {
            var client = _httpClientFactory.CreateClient("API");
            var solicitudes = new List<SolicitudEmpleoViewModel>();
            var estados = new List<string>();

            try
            {
                using var response = await client.GetAsync("api/SolicitudesEmpleo");
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(
                        response,
                        "No se pudieron cargar las solicitudes de empleo.");
                    _logger.LogWarning("La API rechazó el listado de solicitudes. HTTP {StatusCode}.", (int)response.StatusCode);
                }
                else
                {
                    solicitudes = await response.Content.ReadFromJsonAsync<List<SolicitudEmpleoViewModel>>() ?? [];
                    estados = solicitudes
                        .Select(s => s.EstadoSolicitud)
                        .Where(estado => !string.IsNullOrWhiteSpace(estado))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(estado => estado)
                        .ToList();

                    var cargos = solicitudes
                        .Where(s => s.IdCargoNavigation is not null)
                        .Select(s => s.IdCargoNavigation!)
                        .GroupBy(c => c.IdCargo)
                        .Select(group => group.First())
                        .OrderBy(c => c.NombreCargo)
                        .ToList();
                    ViewBag.Cargos = cargos;

                    if (!string.IsNullOrWhiteSpace(filtro) && filtro != "Todas")
                    {
                        if (estados.Contains(filtro, StringComparer.OrdinalIgnoreCase))
                            solicitudes = solicitudes.Where(s => string.Equals(s.EstadoSolicitud, filtro, StringComparison.OrdinalIgnoreCase)).ToList();
                        else
                            filtro = "Todas";
                    }

                    if (cargo is > 0)
                        solicitudes = solicitudes.Where(s => s.IdCargo == cargo.Value).ToList();

                    if (fechaDesde.HasValue)
                    {
                        var inicio = DateOnly.FromDateTime(fechaDesde.Value);
                        solicitudes = solicitudes.Where(s => s.FechaSolicitud >= inicio).ToList();
                    }

                    if (fechaHasta.HasValue)
                    {
                        var fin = DateOnly.FromDateTime(fechaHasta.Value);
                        solicitudes = solicitudes.Where(s => s.FechaSolicitud <= fin).ToList();
                    }

                    if (!string.IsNullOrWhiteSpace(busqueda))
                    {
                        var termino = busqueda.Trim();
                        solicitudes = solicitudes.Where(s =>
                                s.NombresApellidos.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                                (s.Cedula?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (s.Telefono?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (s.Correo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (s.ProfesionOficio?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (s.IdCargoNavigation?.NombreCargo.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false))
                            .ToList();
                    }
                }
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(exception, "No se pudo consultar las solicitudes de empleo.");
                ViewBag.Error = "No se pudo conectar con el servicio de solicitudes de empleo.";
            }

            ViewBag.Filtro = filtro ?? "Todas";
            ViewBag.Estados = estados;
            ViewBag.CargoSeleccionado = cargo;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");
            ViewBag.Busqueda = busqueda;
            return View(solicitudes.OrderByDescending(s => s.FechaSolicitud).ThenBy(s => s.NombresApellidos).ToList());
        }

        // ==========================================
        // NUEVA SOLICITUD - MOSTRAR FORMULARIO
        // ==========================================
        [Authorize(Policy = WebPermissions.SolicitudesEmpleoGestionar)]
        public async Task<IActionResult> NuevaSolicitud()
        {
            var client = _httpClientFactory.CreateClient("API");
            var modelo = new NuevaSolicitudViewModel
            {
                FechaSolicitud = DateOnly.FromDateTime(DateTime.Today),
                EstadoSolicitud = "Pendiente"
            };
            await CargarCargosFormularioAsync(client, modelo);
            return View(modelo);
        }


        // ==========================================
        // NUEVA SOLICITUD - GUARDAR
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = WebPermissions.SolicitudesEmpleoGestionar)]
        public async Task<IActionResult> NuevaSolicitud(
            NuevaSolicitudViewModel modelo)
        {
            var client = _httpClientFactory.CreateClient("API");
            if (!ModelState.IsValid)
            {
                await CargarCargosFormularioAsync(client, modelo);
                return View(modelo);
            }

            try
            {
                using var respuesta = await client.PostAsJsonAsync("api/SolicitudesEmpleo", CrearSolicitudPayload(modelo));
                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["SolicitudesExito"] = "La solicitud de empleo se registró correctamente.";
                    return RedirectToAction(nameof(Solicitudes));
                }

                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(respuesta, "No se pudo registrar la solicitud."));
                _logger.LogWarning("La API rechazó la creación administrativa de una solicitud. HTTP {StatusCode}.", (int)respuesta.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(exception, "No se pudo registrar una solicitud administrativa de empleo.");
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }

            await CargarCargosFormularioAsync(client, modelo);
            return View(modelo);
        }


        // ==========================================
        // VER SOLICITUD
        // ==========================================
        [Authorize(Policy = WebPermissions.SolicitudesEmpleoVer)]
        public async Task<IActionResult> VerSolicitud(int id)
        {
            var client = _httpClientFactory.CreateClient("API");
            try
            {
                using var response = await client.GetAsync($"api/SolicitudesEmpleo/{id}");
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();
                if (!response.IsSuccessStatusCode)
                {
                    TempData["SolicitudesError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo consultar la solicitud.");
                    return RedirectToAction(nameof(Solicitudes));
                }

                var solicitud = await response.Content.ReadFromJsonAsync<SolicitudEmpleoViewModel>();
                if (solicitud is null) return NotFound();

                return View(solicitud);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(exception, "No se pudo cargar la solicitud {IdSolicitud}.", id);
                TempData["SolicitudesError"] = "No se pudo conectar con el servicio de solicitudes de empleo.";
                return RedirectToAction(nameof(Solicitudes));
            }
        }


        // ==========================================
// EDITAR SOLICITUD - MOSTRAR FORMULARIO
// ==========================================
[HttpGet]
[Authorize(Policy = WebPermissions.SolicitudesEmpleoGestionar)]
public async Task<IActionResult> EditarSolicitud(int id)
{
    var client = _httpClientFactory.CreateClient("API");

    try
    {
        using var response = await client.GetAsync($"api/SolicitudesEmpleo/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return NotFound();
        if (!response.IsSuccessStatusCode)
        {
            TempData["SolicitudesError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la solicitud para editar.");
            return RedirectToAction(nameof(Solicitudes));
        }

        var solicitud = await response.Content.ReadFromJsonAsync<SolicitudEmpleoViewModel>();
        if (solicitud is null) return NotFound();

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

                Cargos = []
            };

        await CargarCargosFormularioAsync(client, modelo);
        if (solicitud.IdCargoNavigation is not null &&
            modelo.Cargos.All(c => c.IdCargo != solicitud.IdCargo))
        {
            modelo.Cargos.Add(solicitud.IdCargoNavigation);
        }

        ViewBag.IdSolicitud = id;

        return View(
            "EditarSolicitud",
            modelo
        );
    }
    catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
    {
        _logger.LogError(exception, "No se pudo cargar la solicitud {IdSolicitud} para editar.", id);
        TempData["SolicitudesError"] = "No se pudo conectar con el servicio de solicitudes de empleo.";
        return RedirectToAction(nameof(Solicitudes));
    }
}


        // ==========================================
        // EDITAR SOLICITUD - GUARDAR CAMBIOS
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = WebPermissions.SolicitudesEmpleoGestionar)]
        public async Task<IActionResult> EditarSolicitud(
            int id,
            NuevaSolicitudViewModel modelo)
        {
            var apiClient = _httpClientFactory.CreateClient("API");
            if (!ModelState.IsValid)
            {
                await CargarCargosFormularioAsync(apiClient, modelo);
                ViewBag.IdSolicitud = id;
                return View(modelo);
            }

            try
            {
                using var respuesta = await apiClient.PutAsJsonAsync(
                    $"api/SolicitudesEmpleo/{id}",
                    CrearSolicitudPayload(modelo));
                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["SolicitudesExito"] = "La solicitud de empleo se actualizó correctamente.";
                    return RedirectToAction(nameof(Solicitudes));
                }
                if (respuesta.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(respuesta, "No se pudo actualizar la solicitud."));
                _logger.LogWarning("La API rechazó la actualización de la solicitud {IdSolicitud}. HTTP {StatusCode}.", id, (int)respuesta.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(exception, "No se pudo actualizar la solicitud {IdSolicitud}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
            }

            await CargarCargosFormularioAsync(apiClient, modelo);
            ViewBag.IdSolicitud = id;
            return View(modelo);
        }


        // ==========================================
        // POST: Eliminar solicitud de empleo
        // ==========================================
        [HttpPost]
        [Authorize(Policy = WebPermissions.SolicitudesEmpleoGestionar)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarSolicitud(int id)
        {
            var client = _httpClientFactory.CreateClient("API");

            try
            {
                using var response = await client.DeleteAsync($"api/SolicitudesEmpleo/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["SolicitudesExito"] = "La solicitud de empleo se eliminó correctamente.";
                    return RedirectToAction(nameof(Solicitudes));
                }
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                TempData["SolicitudesError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la solicitud.");
                _logger.LogWarning("La API rechazó la eliminación de la solicitud {IdSolicitud}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(exception, "No se pudo eliminar la solicitud {IdSolicitud}.", id);
                TempData["SolicitudesError"] = "No se pudo conectar con el servicio. La solicitud no se eliminó desde la WEB.";
            }

            return RedirectToAction(nameof(Solicitudes));
        }


// ==========================================
// EMPLEADOS - LISTAR
// ==========================================
[Authorize(Policy = WebPermissions.EmpleadosVer)]
public async Task<IActionResult> Empleados(
    string? filtro = "Todos",
    int? cargo = null,
    string? busqueda = null)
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

        var filtroNormalizado = filtro is "Activos" or "Baja" ? filtro : "Todos";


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

        if (filtroNormalizado == "Activos")
        {
            empleados =
                empleados
                    .Where(e => e.Estado == "Activo")
                    .ToList();
        }
        else if (filtroNormalizado == "Baja")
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

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim();
            empleados = empleados.Where(e =>
                $"{e.Nombres} {e.Apellidos}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                (e.Nombres?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Apellidos?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Cedula?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Telefono?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Correo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.NombreCargo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                e.IdEmpleado.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase)).ToList();
        }


        // ==========================================
        // ENVIAR DATOS A LA VISTA
        // ==========================================

        ViewBag.Filtro = filtroNormalizado;

        ViewBag.CargoSeleccionado = cargo;

        ViewBag.Cargos = cargos;
        ViewBag.Busqueda = busqueda;


        return View(empleados);
    }
    catch (Exception)
    {
        ViewBag.Filtro = filtro is "Activos" or "Baja" ? filtro : "Todos";

        ViewBag.CargoSeleccionado = cargo;

        ViewBag.Cargos =
            new List<CargoViewModel>();
        ViewBag.Busqueda = busqueda;

        return View(
            new List<EmpleadoViewModel>()
        );
    }
}

 
// ==========================================
// NUEVO EMPLEADO - MOSTRAR FORMULARIO
// ==========================================
        [HttpGet]
        [Authorize(Policy = WebPermissions.EmpleadosCrear)]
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
[Authorize(Policy = WebPermissions.EmpleadosCrear)]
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
    [Authorize(Policy = WebPermissions.EmpleadosVer)]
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
[Authorize(Policy = WebPermissions.EmpleadosEditar)]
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
[Authorize(Policy = WebPermissions.EmpleadosEditar)]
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
    [Authorize(Policy = WebPermissions.EmpleadosEditar)]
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
[Authorize(Policy = WebPermissions.EmpleadosEliminar)]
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
    [Authorize(Policy = WebPermissions.ContratosVer)]
    public async Task<IActionResult> Contratos(string? filtro = "Todos", string? busqueda = null)
    {
        var client =
            _httpClientFactory.CreateClient("API");

        try
        {
            using var response = await client.GetAsync("api/Contratos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los contratos.");
                return View(new List<ContratoViewModel>());
            }

            var contratos = await response.Content.ReadFromJsonAsync<List<ContratoViewModel>>() ?? [];
            var filtroNormalizado = filtro is "Activos" or "Finalizados" ? filtro : "Todos";
            if (filtroNormalizado == "Activos")
                contratos = contratos.Where(c => string.Equals(c.Estado, "Activo", StringComparison.OrdinalIgnoreCase)).ToList();
            else if (filtroNormalizado == "Finalizados")
                contratos = contratos.Where(c => !string.Equals(c.Estado, "Activo", StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                contratos = contratos.Where(c =>
                    c.IdContrato.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    $"{c.NombresEmpleado} {c.ApellidosEmpleado}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (c.NombresEmpleado?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.ApellidosEmpleado?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.NombreCargo?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.TipoContrato?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Estado?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            ViewBag.Filtro = filtroNormalizado;
            ViewBag.Busqueda = busqueda;
            return View(contratos.OrderByDescending(c => c.FechaInicio).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los contratos desde la API.");
            ViewBag.Error = "No se pudo conectar con el servicio de contratos.";
            ViewBag.Filtro = filtro is "Activos" or "Finalizados" ? filtro : "Todos";
            ViewBag.Busqueda = busqueda;
            return View(new List<ContratoViewModel>());
        }
    }

    // ==========================================
    // NUEVO CONTRATO - MOSTRAR FORMULARIO
    // ==========================================
    [HttpGet]
    [Authorize(Policy = WebPermissions.ContratosGestionar)]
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
[Authorize(Policy = WebPermissions.ContratosGestionar)]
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
