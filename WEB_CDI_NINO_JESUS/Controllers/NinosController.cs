using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class NinosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<NinosController> _logger;

    public NinosController(
        IHttpClientFactory httpClientFactory,
        ILogger<NinosController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Index(string? busqueda, string estado = "Todos")
    {
        var client = _httpClientFactory.CreateClient("API");
        var ninos = new List<NinoViewModel>();

        try
        {
            using var response = await client.GetAsync("api/Ninos");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await MensajeApiAsync(
                    response,
                    "No se pudo cargar el listado de niños.");
                _logger.LogWarning(
                    "La API rechazó la consulta de niños. HTTP {StatusCode}.",
                    (int)response.StatusCode);
            }
            else
            {
                ninos = await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
            }
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el listado de niños desde la API.");
            ViewBag.Error = "No se pudo conectar con el servicio de niños. Inténtelo nuevamente.";
        }

        var estadoNormalizado = estado is "Activos" or "Inactivos" ? estado : "Todos";
        if (estadoNormalizado == "Activos")
            ninos = ninos.Where(nino => nino.Activo).ToList();
        else if (estadoNormalizado == "Inactivos")
            ninos = ninos.Where(nino => !nino.Activo).ToList();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim();
            ninos = ninos.Where(nino =>
                    $"{nino.NombreNino} {nino.ApellidoNino}".Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    nino.NombreNino.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    nino.ApellidoNino.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (nino.NombreConocido?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        ViewBag.Busqueda = busqueda;
        ViewBag.Estado = estadoNormalizado;
        return View(ninos);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Ninos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["NinosError"] = await MensajeApiAsync(
                    response,
                    "No se pudo cargar el detalle del niño.");
                _logger.LogWarning(
                    "La API rechazó la consulta del niño {IdNino}. HTTP {StatusCode}.", id, (int)response.StatusCode);
                return RedirectToAction(nameof(Index));
            }

            var nino = await response.Content.ReadFromJsonAsync<NinoViewModel>();
            if (nino is null)
                return NotFound();

            var detalle = await CargarRelacionesAsync(client, nino);
            return View(detalle);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el detalle del niño {IdNino}.", id);
            TempData["NinosError"] = "No se pudo conectar con el servicio para cargar el detalle del niño.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public IActionResult Crear()
    {
        PrepararFormulario("Crear");
        return View("Formulario", new NinoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Crear(NinoViewModel model)
    {
        PrepararFormulario("Crear");
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/Ninos", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El registro del niño se guardó correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await MensajeApiAsync(
                response,
                "No se pudo registrar al niño."));
            _logger.LogWarning(
                "La API rechazó el registro de un niño. HTTP {StatusCode}.",
                (int)response.StatusCode);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo enviar el registro de un niño a la API.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos del formulario se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Ninos/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["NinosError"] = await MensajeApiAsync(
                    response,
                    "No se pudo cargar el registro para editar.");
                return RedirectToAction(nameof(Index));
            }

            var nino = await response.Content.ReadFromJsonAsync<NinoViewModel>();
            if (nino is null)
                return NotFound();

            PrepararFormulario("Editar");
            return View("Formulario", nino);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el niño {IdNino} para editar.", id);
            TempData["NinosError"] = "No se pudo conectar con el servicio para editar el registro.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Editar(int id, NinoViewModel model)
    {
        model.IdNino = id;
        PrepararFormulario("Editar");
        if (!ModelState.IsValid)
            return View("Formulario", model);

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/Ninos/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "Los datos del niño se actualizaron correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            ModelState.AddModelError(string.Empty, await MensajeApiAsync(
                response,
                "No se pudieron actualizar los datos del niño."));
            _logger.LogWarning(
                "La API rechazó la actualización del niño {IdNino}. HTTP {StatusCode}.",
                id,
                (int)response.StatusCode);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar el niño {IdNino}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos del formulario se conservaron.");
        }

        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.NinosGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Ninos/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["NinosExito"] = "El registro del niño se eliminó correctamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["NinosError"] = response.StatusCode == HttpStatusCode.InternalServerError
                ? "No se pudo eliminar el registro. Puede tener matrículas u otros datos relacionados; no se modificaron esos datos."
                : await MensajeApiAsync(response, "No se pudo eliminar el registro del niño.");
            _logger.LogWarning(
                "La API rechazó la eliminación del niño {IdNino}. HTTP {StatusCode}.",
                id,
                (int)response.StatusCode);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar el niño {IdNino}.", id);
            TempData["NinosError"] = "No se pudo conectar con el servicio. El registro no se eliminó desde la WEB.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void PrepararFormulario(string accion)
    {
        ViewData["FormAction"] = accion;
        ViewData["Title"] = accion == "Crear" ? "Registrar niño" : "Editar niño";
    }

    private async Task<NinoDetalleViewModel> CargarRelacionesAsync(
        HttpClient client,
        NinoViewModel nino)
    {
        var detalle = new NinoDetalleViewModel { Nino = nino };

        if (User.HasPermission(WebPermissions.SaludVer))
        {
            var salud = await ObtenerListaAsync<SaludViewModel>(
                client, "api/Saluds", "No se pudo cargar la información de salud del niño.");
            if (salud.Error is not null)
                detalle.ErrorSalud = salud.Error;
            else
                detalle.Salud = salud.Items!.FirstOrDefault(s => s.IdNino == nino.IdNino);
        }

        if (User.HasPermission(WebPermissions.HabitosVer))
        {
            var habitos = await ObtenerListaAsync<HabitoViewModel>(
                client, "api/Habitos", "No se pudo cargar la información de hábitos del niño.");
            if (habitos.Error is not null)
                detalle.ErrorHabitos = habitos.Error;
            else
                detalle.Habito = habitos.Items!.FirstOrDefault(h => h.IdNino == nino.IdNino);
        }

        if (User.HasPermission(WebPermissions.VacunasVer))
        {
            var registros = await ObtenerListaAsync<NinoVacunaViewModel>(
                client, "api/NinoVacunas", "No se pudieron cargar los registros de vacunación.");
            var vacunas = await ObtenerListaAsync<VacunaViewModel>(
                client, "api/Vacunas", "No se pudo cargar el catálogo de vacunas.");
            if (registros.Error is not null || vacunas.Error is not null)
            {
                detalle.ErrorVacunas = registros.Error ?? vacunas.Error;
            }
            else
            {
                var vacunasPorId = vacunas.Items!.ToDictionary(v => v.IdVacuna);
                detalle.Vacunas = registros.Items!
                    .Where(registro => registro.IdNino == nino.IdNino)
                    .Select(registro =>
                    {
                        if (vacunasPorId.TryGetValue(registro.IdVacuna, out var vacuna))
                        {
                            registro.NombreVacuna = vacuna.NombreVacuna;
                            registro.DescripcionVacuna = vacuna.Descripcion;
                        }
                        return registro;
                    })
                    .OrderBy(registro => registro.NombreVacuna)
                    .ToList();
            }
        }

        if (User.HasPermission(WebPermissions.FamiliaresVer))
        {
            var relaciones = await ObtenerListaAsync<NinoFamiliarRelacionViewModel>(
                client, "api/NinoFamiliars", "No se pudieron cargar los vínculos familiares.");
            var familiares = await ObtenerListaAsync<FamiliarViewModel>(
                client, "api/Familiars", "No se pudieron cargar los familiares.");

            if (relaciones.Error is not null || familiares.Error is not null)
            {
                detalle.ErrorFamiliares = relaciones.Error ?? familiares.Error;
            }
            else
            {
                var familiaresPorId = familiares.Items!.ToDictionary(f => f.IdFamiliar);
                detalle.Familiares = relaciones.Items!
                    .Where(relacion => relacion.IdNino == nino.IdNino && familiaresPorId.ContainsKey(relacion.IdFamiliar))
                    .Select(relacion => new NinoFamiliarRelacionViewModel
                    {
                        IdNino = relacion.IdNino,
                        IdFamiliar = relacion.IdFamiliar,
                        Parentesco = relacion.Parentesco,
                        Familiar = familiaresPorId[relacion.IdFamiliar]
                    })
                    .ToList();
            }
        }

        var puedeVerResponsables = User.HasPermission(WebPermissions.ResponsablesVer);
        var puedeVerContactos = User.HasPermission(WebPermissions.ContactosEmergenciaVer);
        var puedeVerMatriculas = User.HasPermission(WebPermissions.MatriculasVer);
        if ((puedeVerResponsables || puedeVerContactos) && !puedeVerMatriculas)
        {
            const string error = "La API requiere el permiso matriculas.ver para relacionar estos datos con el niño.";
            if (puedeVerResponsables) detalle.ErrorResponsables = error;
            if (puedeVerContactos) detalle.ErrorContactos = error;
        }
        else if (puedeVerMatriculas)
        {
            var matriculas = await ObtenerListaAsync<MatriculaViewModel>(
                client, "api/Matriculas", "No se pudieron cargar las matrículas del niño.");
            if (matriculas.Error is not null)
            {
                detalle.ErrorMatriculas = matriculas.Error;
                if (puedeVerResponsables) detalle.ErrorResponsables = matriculas.Error;
                if (puedeVerContactos) detalle.ErrorContactos = matriculas.Error;
            }
            else
            {
                detalle.Matriculas = matriculas.Items!
                    .Where(matricula => matricula.IdNino == nino.IdNino)
                    .ToList();
                var idsMatricula = detalle.Matriculas.Select(m => m.IdMatricula).ToHashSet();

                if (puedeVerResponsables)
                {
                    var vinculos = await ObtenerListaAsync<MatriculaResponsableViewModel>(
                        client, "api/MatriculaResponsables", "No se pudieron cargar los vínculos con responsables.");
                    var responsables = await ObtenerListaAsync<ResponsableViewModel>(
                        client, "api/Responsables", "No se pudieron cargar los responsables.");

                    if (vinculos.Error is not null || responsables.Error is not null)
                    {
                        detalle.ErrorResponsables = vinculos.Error ?? responsables.Error;
                    }
                    else
                    {
                        var responsablesPorId = responsables.Items!.ToDictionary(r => r.IdResponsable);
                        detalle.Responsables = vinculos.Items!
                            .Where(vinculo => idsMatricula.Contains(vinculo.IdMatricula) && responsablesPorId.ContainsKey(vinculo.IdResponsable))
                            .Select(vinculo => new MatriculaResponsableViewModel
                            {
                                IdMatricula = vinculo.IdMatricula,
                                IdResponsable = vinculo.IdResponsable,
                                Parentesco = vinculo.Parentesco,
                                Responsable = responsablesPorId[vinculo.IdResponsable]
                            })
                            .ToList();
                    }
                }

                if (puedeVerContactos)
                {
                    var contactos = await ObtenerListaAsync<ContactoEmergenciaViewModel>(
                        client, "api/ContactosEmergencia", "No se pudieron cargar los contactos de emergencia.");
                    if (contactos.Error is not null)
                    {
                        detalle.ErrorContactos = contactos.Error;
                    }
                    else
                    {
                        var matriculasPorId = detalle.Matriculas.ToDictionary(m => m.IdMatricula);
                        detalle.ContactosEmergencia = contactos.Items!
                            .Where(contacto => idsMatricula.Contains(contacto.IdMatricula))
                            .Select(contacto =>
                            {
                                var matricula = matriculasPorId[contacto.IdMatricula];
                                contacto.IdNino = nino.IdNino;
                                contacto.MatriculaDescripcion = $"Matrícula #{matricula.IdMatricula}" +
                                    (string.IsNullOrWhiteSpace(matricula.AreaCdi) ? string.Empty : $" · {matricula.AreaCdi}") +
                                    (string.IsNullOrWhiteSpace(matricula.Nivel) ? string.Empty : $" · {matricula.Nivel}");
                                return contacto;
                            })
                            .ToList();
                    }
                }
            }
        }

        if (User.HasPermission(WebPermissions.RetirosVer) && User.HasPermission(WebPermissions.MatriculasVer))
        {
            if (detalle.Matriculas.Count == 0 && detalle.ErrorMatriculas is not null)
            {
                detalle.ErrorPersonasAutorizadas = detalle.ErrorMatriculas;
            }
            else if (detalle.Matriculas.Count > 0)
            {
                var retiros = await ObtenerListaAsync<RetiroPersonalViewModel>(
                    client, "api/PersonaRetiros", "No se pudieron cargar las personas autorizadas para retiro.");
                if (retiros.Error is not null)
                    detalle.ErrorPersonasAutorizadas = retiros.Error;
                else
                {
                    var matriculasPorId = detalle.Matriculas.ToDictionary(m => m.IdMatricula);
                    detalle.PersonasAutorizadas = retiros.Items!
                        .Where(retiro => matriculasPorId.ContainsKey(retiro.IdMatricula))
                        .Select(retiro =>
                        {
                            retiro.NombreNino = nino.NombreNino + " " + nino.ApellidoNino;
                            var matricula = matriculasPorId[retiro.IdMatricula];
                            retiro.FechaMatricula = matricula.FechaMatricula;
                            retiro.AreaCdi = matricula.AreaCdi;
                            retiro.Nivel = matricula.Nivel;
                            return retiro;
                        })
                        .OrderBy(retiro => retiro.Nombre)
                        .ToList();
                }
            }
        }

        if (User.HasPermission(WebPermissions.DocumentosVer) && User.HasPermission(WebPermissions.MatriculasVer))
        {
            if (detalle.Matriculas.Count == 0 && detalle.ErrorMatriculas is not null)
                detalle.ErrorDocumentos = detalle.ErrorMatriculas;
            else if (detalle.Matriculas.Count > 0)
            {
                var documentos = await ObtenerListaAsync<DocumentoViewModel>(
                    client, "api/Documentos", "No se pudieron cargar los documentos de las matrículas.");
                if (documentos.Error is not null)
                    detalle.ErrorDocumentos = documentos.Error;
                else
                {
                    var matriculasPorId = detalle.Matriculas.ToDictionary(m => m.IdMatricula);
                    detalle.Documentos = documentos.Items!
                        .Where(documento => matriculasPorId.ContainsKey(documento.IdMatricula))
                        .OrderBy(documento => documento.IdMatricula)
                        .ThenBy(documento => documento.IdTipoDocumento)
                        .ToList();
                    if (User.HasPermission(WebPermissions.TiposDocumentoVer) && detalle.Documentos.Count > 0)
                    {
                        var tipos = await ObtenerListaAsync<TipoDocumentoViewModel>(
                            client, "api/TipoDocumentos", "No se pudo cargar el catálogo de documentos.");
                        if (tipos.Error is null)
                        {
                            var nombres = tipos.Items!.ToDictionary(tipo => tipo.IdTipoDocumento, tipo => tipo.NombreDocumento);
                            foreach (var documento in detalle.Documentos)
                                documento.NombreTipoDocumento = nombres.GetValueOrDefault(documento.IdTipoDocumento);
                        }
                    }
                }
            }
        }

        return detalle;
    }

    private async Task<(List<T>? Items, string? Error)> ObtenerListaAsync<T>(
        HttpClient client,
        string endpoint,
        string mensajeError)
    {
        try
        {
            using var response = await client.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Consulta de {Endpoint} falló con HTTP {StatusCode}.", endpoint, (int)response.StatusCode);
                return (null, await MensajeApiAsync(response, mensajeError));
            }

            return (await response.Content.ReadFromJsonAsync<List<T>>() ?? [], null);
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo consultar {Endpoint}.", endpoint);
            return (null, mensajeError);
        }
    }

    private static object CrearPayload(NinoViewModel model) => new
    {
        model.NombreNino,
        model.ApellidoNino,
        model.NombreConocido,
        model.LugarNacimiento,
        model.DepartamentoNacimiento,
        model.MunicipioNacimiento,
        FechaNacimiento = model.FechaNacimiento!.Value,
        model.Direccion,
        model.TieneHermanos,
        model.HermanosMenores7,
        model.HermanosMayores7,
        model.Activo
    };

    private static async Task<string> MensajeApiAsync(HttpResponseMessage response, string predeterminado)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return "La API no pudo autenticar la solicitud. Cierra sesión e inicia sesión nuevamente.";
        if (response.StatusCode == HttpStatusCode.Forbidden)
            return "No tienes permiso para consultar esta información.";

        try
        {
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = document.RootElement;
            foreach (var key in new[] { "mensaje", "detail", "title" })
            {
                if (root.TryGetProperty(key, out var value) &&
                    value.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(value.GetString()))
                    return value.GetString()!;
            }

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = errors.EnumerateObject()
                    .SelectMany(error => error.Value.ValueKind == JsonValueKind.Array
                        ? error.Value.EnumerateArray()
                            .Where(value => value.ValueKind == JsonValueKind.String)
                            .Select(value => value.GetString())
                        : Enumerable.Empty<string?>())
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();
                if (messages.Length > 0)
                    return string.Join(" ", messages);
            }
        }
        catch (JsonException)
        {
            // El cuerpo no contiene JSON legible; se usa el mensaje general.
        }

        return predeterminado;
    }
}
