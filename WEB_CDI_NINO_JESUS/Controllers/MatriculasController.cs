using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_CDI_NINO_JESUS.Models;
using WEB_CDI_NINO_JESUS.Security;
using WEB_CDI_NINO_JESUS.Services;

namespace WEB_CDI_NINO_JESUS.Controllers;

public sealed class MatriculasController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<MatriculasController> _logger;

    public MatriculasController(IHttpClientFactory httpClientFactory, ILogger<MatriculasController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Index(string? busqueda, int? idNino)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync("api/Matriculas");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar las matrículas.");
                return View(new List<MatriculaViewModel>());
            }

            var matriculas = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
            var ninos = await CargarNinosAsync(client);
            var ninosPorId = ninos.ToDictionary(n => n.IdNino);
            foreach (var matricula in matriculas)
                matricula.NombreNino = ninosPorId.TryGetValue(matricula.IdNino, out var nino)
                    ? $"{nino.NombreNino} {nino.ApellidoNino}"
                    : $"Niño #{matricula.IdNino}";

            if (idNino.HasValue)
                matriculas = matriculas.Where(m => m.IdNino == idNino.Value).ToList();
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                matriculas = matriculas.Where(m =>
                    m.NombreNino!.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    m.IdMatricula.ToString().Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    (m.AreaCdi?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (m.Nivel?.Contains(termino, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            ViewBag.Busqueda = busqueda;
            ViewBag.IdNino = idNino;
            return View(matriculas.OrderByDescending(m => m.FechaMatricula).ThenBy(m => m.IdMatricula).ToList());
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar el listado de matrículas.");
            ViewBag.Error = "No se pudo conectar con el servicio de matrículas.";
            return View(new List<MatriculaViewModel>());
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> Detalle(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Matriculas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["MatriculasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la matrícula.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
            if (model is null)
                return NotFound();

            var nino = (await CargarNinosAsync(client)).FirstOrDefault(n => n.IdNino == model.IdNino);
            model.NombreNino = nino is null ? $"Niño #{model.IdNino}" : $"{nino.NombreNino} {nino.ApellidoNino}";
            var detalle = new MatriculaDetalleViewModel { Matricula = model };
            await CargarResponsablesAsync(client, detalle);
            await CargarDocumentosAsync(client, detalle);
            await CargarCasasAsync(client, detalle);
            return View(detalle);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la matrícula {IdMatricula}.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio para cargar la matrícula.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Asistente(int? idNino = null, int? idMatricula = null)
    {
        if (!idNino.HasValue && idMatricula is > 0)
        {
            using var matriculaResponse = await _httpClientFactory.CreateClient("API").GetAsync($"api/Matriculas/{idMatricula.Value}");
            if (matriculaResponse.IsSuccessStatusCode)
            {
                var matricula = await matriculaResponse.Content.ReadFromJsonAsync<MatriculaViewModel>();
                idNino = matricula?.IdNino;
            }
        }

        var model = new RegistroIntegralMatriculaViewModel { IdNino = idNino };
        await CargarNinosAsistenteAsync();
        await CargarPersonasAsistenteAsync();
        await CargarCatalogosAsistenteAsync();
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> BuscarPersonas(string? termino)
    {
        using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Personas?termino={Uri.EscapeDataString(termino ?? string.Empty)}");
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);
        return Content(await response.Content.ReadAsStringAsync(), "application/json");
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    public async Task<IActionResult> HistorialParaAsistente(int idNino)
    {
        using var response = await _httpClientFactory.CreateClient("API").GetAsync("api/Matriculas");
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);
        var all = await response.Content.ReadFromJsonAsync<List<MatriculaViewModel>>() ?? [];
        return Json(all.Where(x => x.IdNino == idNino).OrderByDescending(x => x.FechaMatricula));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Asistente(RegistroIntegralMatriculaViewModel model)
    {
        if (model.RegistrarNino && !User.HasPermission(WebPermissions.NinosGestionar)) return Forbid();
        foreach (var key in ModelState.Keys.Where(k => k.StartsWith("NuevoNino.", StringComparison.Ordinal)).ToList())
            ModelState.Remove(key);
        if (model.RegistrarNino)
        {
            if (!model.NuevoNino.TieneHermanos)
            {
                model.NuevoNino.HermanosMenores7 = null;
                model.NuevoNino.HermanosMayores7 = null;
            }
            TryValidateModel(model.NuevoNino, nameof(model.NuevoNino));
        }
        else if (!model.IdNino.HasValue || model.IdNino <= 0)
            ModelState.AddModelError(nameof(model.IdNino), "Seleccione un niño o indique que va a registrar uno nuevo.");

        var vinculadas = model.Personas.Select((p, i) => (Persona: p, Indice: i))
            .Where(x => x.Persona.EsResponsable || x.Persona.EsFamiliar || x.Persona.EsContactoEmergencia || x.Persona.EsAutorizadaRetiro).ToList();
        foreach (var (persona, indice) in vinculadas)
        {
            var prefijo = $"Personas[{indice}]";
            if (!persona.IdPersonaExistente.HasValue && (string.IsNullOrWhiteSpace(persona.Nombres) || string.IsNullOrWhiteSpace(persona.Apellidos)))
                ModelState.AddModelError(prefijo, "Ingrese nombre y apellidos o seleccione una persona existente.");
            if (persona.EsResponsable && string.IsNullOrWhiteSpace(persona.ParentescoResponsable)) ModelState.AddModelError(prefijo, "Indique el parentesco del responsable.");
            if (persona.EsFamiliar && string.IsNullOrWhiteSpace(persona.ParentescoFamiliar)) ModelState.AddModelError(prefijo, "Indique el parentesco del familiar.");
            if (persona.EsContactoEmergencia && string.IsNullOrWhiteSpace(persona.ParentescoEmergencia)) ModelState.AddModelError(prefijo, "Indique el parentesco del contacto de emergencia.");
            if (persona.EsAutorizadaRetiro && string.IsNullOrWhiteSpace(persona.ParentescoRetiro)) ModelState.AddModelError(prefijo, "Indique el parentesco de la persona autorizada.");
        }
        if (vinculadas.Where(x => x.Persona.IdPersonaExistente.HasValue).GroupBy(x => x.Persona.IdPersonaExistente).Any(g => g.Count() > 1))
            ModelState.AddModelError(nameof(model.Personas), "Use una sola ficha por persona y marque en ella todas sus funciones.");
        if (model.IncluirSalud && new[] { model.Salud.NacimientoTermino, model.Salud.TipoParto, model.Salud.Enfermedades, model.Salud.TipoAlergia, model.Salud.TipoDiscapacidad, model.Salud.CuidadosEnfermedad, model.Salud.Observaciones }.All(string.IsNullOrWhiteSpace) && model.Salud.LloroAlNacer is null && model.Salud.Alergias is null && model.Salud.Discapacidad is null)
            ModelState.AddModelError(nameof(model.Salud), "Ingrese al menos un dato de salud o desactive esta sección.");
        if (model.IncluirHabitos && new[] { model.Habitos.Apetito, model.Habitos.Sueno, model.Habitos.PreferenciaMusica, model.Habitos.Comportamiento, model.Habitos.TipoJuego, model.Habitos.Miedos, model.Habitos.Observaciones }.All(string.IsNullOrWhiteSpace) && model.Habitos.SuccionDedo is null && model.Habitos.UsoChupete is null && model.Habitos.UsaColchon is null && model.Habitos.UsaAlmohada is null && model.Habitos.PresentaBerrinches is null && model.Habitos.ControlEsfinteres is null)
            ModelState.AddModelError(nameof(model.Habitos), "Ingrese al menos un dato de hábitos o desactive esta sección.");
        if (model.DosisVacunas.Any(x => x.IdVacuna.HasValue && x.Aplicada && !x.FechaAplicacion.HasValue))
            ModelState.AddModelError(nameof(model.DosisVacunas), "Indique la fecha de toda dosis marcada como aplicada.");
        if (model.Documentos.Any(x => x.IdTipoDocumento.HasValue && x.Entregado && !x.FechaEntrega.HasValue))
            ModelState.AddModelError(nameof(model.Documentos), "Indique la fecha de entrega de cada documento marcado como entregado.");
        if (model.IncluirCasa && (string.IsNullOrWhiteSpace(model.TipoCasa) || string.IsNullOrWhiteSpace(model.TituloPropiedad) || string.IsNullOrWhiteSpace(model.EstadoCasa)))
            ModelState.AddModelError(nameof(model.IncluirCasa), "Complete tipo, título y estado de la vivienda.");

        if (!ModelState.IsValid)
        {
            await CargarNinosAsistenteAsync();
            await CargarPersonasAsistenteAsync();
            await CargarCatalogosAsistenteAsync();
            return View(model);
        }

        var nuevoNino = new
        {
            model.NuevoNino.NombreNino, model.NuevoNino.ApellidoNino, model.NuevoNino.NombreConocido,
            model.NuevoNino.LugarNacimiento, model.NuevoNino.DepartamentoNacimiento, model.NuevoNino.MunicipioNacimiento,
            FechaNacimiento = model.NuevoNino.FechaNacimiento!.Value, model.NuevoNino.Direccion, model.NuevoNino.TieneHermanos,
            model.NuevoNino.HermanosMenores7, model.NuevoNino.HermanosMayores7, model.NuevoNino.Activo
        };
        var payload = new
        {
            Nino = new { model.IdNino, Nuevo = model.RegistrarNino ? nuevoNino : null },
            Matricula = new { model.FechaMatricula, model.AreaCdi, model.Nivel, model.CuotaMensual, model.Observaciones },
            model.IdMatriculaVigenteACerrar, model.ConfirmarCierreMatriculaVigente, model.FechaFinMatriculaAnterior,
            MatriculasLegadas = model.MatriculasLegadas,
            Personas = vinculadas.Select(x => new { Referencia = $"persona{x.Indice}", x.Persona.IdPersonaExistente, Nueva = x.Persona.IdPersonaExistente.HasValue ? null : new { Nombres = x.Persona.Nombres, Apellidos = x.Persona.Apellidos, TipoDocumento = x.Persona.TipoDocumento, NumeroDocumento = x.Persona.NumeroDocumento, TelefonoPrincipal = x.Persona.Telefono, DireccionPrincipal = x.Persona.Direccion } }).ToArray(),
            Responsables = vinculadas.Where(x => x.Persona.EsResponsable).Select(x => new { Persona = $"persona{x.Indice}", Parentesco = x.Persona.ParentescoResponsable, Perfil = new { x.Persona.Edad, x.Persona.Ocupacion, x.Persona.Escolaridad, x.Persona.LugarTrabajo, x.Persona.TelefonoTrabajo, x.Persona.HorarioTrabajo, x.Persona.Salario, x.Persona.EstadoCivil } }).ToArray(),
            Familiares = vinculadas.Where(x => x.Persona.EsFamiliar).Select(x => new { Persona = $"persona{x.Indice}", Parentesco = x.Persona.ParentescoFamiliar, Perfil = new { x.Persona.Edad, x.Persona.Escolaridad, x.Persona.Ocupacion, x.Persona.LugarTrabajo } }).ToArray(),
            ContactosEmergencia = vinculadas.Where(x => x.Persona.EsContactoEmergencia).Select(x => new { Persona = $"persona{x.Indice}", Parentesco = x.Persona.ParentescoEmergencia, x.Persona.EsPrincipal }).ToArray(),
            PersonasAutorizadas = vinculadas.Where(x => x.Persona.EsAutorizadaRetiro).Select(x => new { Persona = $"persona{x.Indice}", Parentesco = x.Persona.ParentescoRetiro, x.Persona.HorarioRetiro, EsAutorizada = true, Observaciones = x.Persona.ObservacionesRetiro }).ToArray(),
            Salud = model.IncluirSalud ? model.Salud : null,
            Habitos = model.IncluirHabitos ? model.Habitos : null,
            DosisVacunas = model.DosisVacunas.Where(x => x.IdVacuna.HasValue).Select(x => new { IdVacuna = x.IdVacuna!.Value, x.NumeroDosis, x.Aplicada, x.FechaAplicacion, x.Observacion }).ToArray(),
            Documentos = model.Documentos.Where(x => x.IdTipoDocumento.HasValue).Select(x => new { IdTipoDocumento = x.IdTipoDocumento!.Value, x.Entregado, x.FechaEntrega, x.Observacion }).ToArray(),
            Casa = model.IncluirCasa ? new { model.TipoCasa, model.TituloPropiedad, model.EstadoCasa } : null
        };
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/matriculas/registro-integral", payload);
            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<RegistroIntegralMatriculaResponseViewModel>();
                TempData["MatriculasExito"] = "La matrícula y el expediente inicial se registraron correctamente.";
                return RedirectToAction(nameof(Detalle), new { id = creada?.IdMatricula });
            }
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo completar el registro integral."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "Falló el asistente de matrícula integral.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. La transacción no se completó.");
        }
        await CargarNinosAsistenteAsync();
        await CargarPersonasAsistenteAsync();
        await CargarCatalogosAsistenteAsync();
        return View(model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Crear(int? idNino = null)
    {
        var model = new MatriculaViewModel { FechaMatricula = DateOnly.FromDateTime(DateTime.Today), IdNino = idNino ?? 0 };
        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Crear(MatriculaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PostAsJsonAsync("api/Matriculas", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
                TempData["MatriculasExito"] = "La matrícula se registró correctamente.";
                if (creada is not null)
                    return RedirectToAction(nameof(Detalle), new { id = creada.IdMatricula });
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo registrar la matrícula."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo registrar la matrícula del niño {IdNino}.", model.IdNino);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpGet]
    [Authorize(Policy = WebPermissions.MatriculasVer)]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Editar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.GetAsync($"api/Matriculas/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["MatriculasError"] = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo cargar la matrícula para editar.");
                return RedirectToAction(nameof(Index));
            }

            var model = await response.Content.ReadFromJsonAsync<MatriculaViewModel>();
            if (model is null)
                return NotFound();
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudo cargar la matrícula {IdMatricula} para editar.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio para editar la matrícula.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    [Authorize(Policy = WebPermissions.NinosVer)]
    public async Task<IActionResult> Editar(int id, MatriculaViewModel model)
    {
        model.IdMatricula = id;
        if (!ModelState.IsValid)
        {
            await CargarOpcionesNinoAsync(model);
            return View("Formulario", model);
        }

        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.PutAsJsonAsync($"api/Matriculas/{id}", CrearPayload(model));
            if (response.IsSuccessStatusCode)
            {
                TempData["MatriculasExito"] = "La matrícula se actualizó correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            ModelState.AddModelError(string.Empty, await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo actualizar la matrícula."));
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo actualizar la matrícula {IdMatricula}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servicio. Los datos se conservaron.");
        }

        await CargarOpcionesNinoAsync(model);
        return View("Formulario", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = WebPermissions.MatriculasGestionar)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var client = _httpClientFactory.CreateClient("API");
        try
        {
            using var response = await client.DeleteAsync($"api/Matriculas/{id}");
            if (response.IsSuccessStatusCode)
                TempData["MatriculasExito"] = "La matrícula se eliminó correctamente.";
            else
            {
                TempData["MatriculasError"] = response.StatusCode == HttpStatusCode.InternalServerError
                    ? "No se pudo eliminar la matrícula. Puede tener responsables, contactos u otros datos asociados."
                    : await ApiResponseHelper.ErrorMessageAsync(response, "No se pudo eliminar la matrícula.");
                _logger.LogWarning("La API rechazó la eliminación de la matrícula {IdMatricula}. HTTP {StatusCode}.", id, (int)response.StatusCode);
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "No se pudo eliminar la matrícula {IdMatricula}.", id);
            TempData["MatriculasError"] = "No se pudo conectar con el servicio. La matrícula no se eliminó desde la WEB.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<NinoViewModel>> CargarNinosAsync(HttpClient client)
    {
        if (!User.HasPermission(WebPermissions.NinosVer))
            return [];
        using var response = await client.GetAsync("api/Ninos");
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("La API no permitió consultar los niños.");
        return await response.Content.ReadFromJsonAsync<List<NinoViewModel>>() ?? [];
    }

    private async Task CargarOpcionesNinoAsync(MatriculaViewModel model)
    {
        try
        {
            var ninos = await CargarNinosAsync(_httpClientFactory.CreateClient("API"));
            model.Ninos = ninos.OrderBy(n => n.ApellidoNino).ThenBy(n => n.NombreNino)
                .Select(n => new SelectListItem
                {
                    Value = n.IdNino.ToString(),
                    Text = $"{n.ApellidoNino}, {n.NombreNino} · #{n.IdNino}",
                    Selected = n.IdNino == model.IdNino
                }).ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los niños para el formulario de matrícula.");
            ModelState.AddModelError(string.Empty, "No se pudo cargar la lista de niños.");
            model.Ninos = [];
        }
    }

    private async Task CargarNinosAsistenteAsync()
    {
        try
        {
            var ninos = await CargarNinosAsync(_httpClientFactory.CreateClient("API"));
            ViewBag.Ninos = ninos.OrderBy(n => n.ApellidoNino).ThenBy(n => n.NombreNino)
                .Select(n => new SelectListItem($"{n.ApellidoNino}, {n.NombreNino} · #{n.IdNino}", n.IdNino.ToString())).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudieron cargar niños para el asistente de matrícula.");
            ViewBag.Ninos = new List<SelectListItem>();
            ViewBag.Error = "No se pudo cargar la lista de niños existentes.";
        }
    }

    private async Task CargarPersonasAsistenteAsync(string? termino = null)
    {
        try
        {
            using var response = await _httpClientFactory.CreateClient("API").GetAsync($"api/Personas?termino={Uri.EscapeDataString(termino ?? string.Empty)}");
            ViewBag.Personas = response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<List<PersonaOpcionViewModel>>() ?? [] : new List<PersonaOpcionViewModel>();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudieron cargar personas para reutilización.");
            ViewBag.Personas = new List<PersonaOpcionViewModel>();
        }
    }

    private async Task CargarCatalogosAsistenteAsync()
    {
        var client = _httpClientFactory.CreateClient("API");
        ViewBag.Vacunas = User.HasPermission(WebPermissions.VacunasVer)
            ? await ObtenerOpcionesAsync<VacunaViewModel>(client, "api/Vacunas", x => x.IdVacuna.ToString(), x => x.NombreVacuna)
            : new List<SelectListItem>();
        ViewBag.TiposDocumento = User.HasPermission(WebPermissions.DocumentosVer)
            ? await ObtenerOpcionesAsync<TipoDocumentoViewModel>(client, "api/TipoDocumentos", x => x.IdTipoDocumento.ToString(), x => $"{x.NombreDocumento} ({(x.Obligatorio ? "obligatorio" : "opcional")})")
            : new List<SelectListItem>();
    }

    private async Task<List<SelectListItem>> ObtenerOpcionesAsync<T>(HttpClient client, string endpoint, Func<T, string> value, Func<T, string> text)
    {
        try
        {
            using var response = await client.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode) return [];
            var records = await response.Content.ReadFromJsonAsync<List<T>>() ?? [];
            return records.Select(x => new SelectListItem(text(x), value(x))).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudo cargar el catálogo {Endpoint} para el asistente.", endpoint);
            return [];
        }
    }

    private async Task CargarResponsablesAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        try
        {
            using var response = await client.GetAsync("api/MatriculaResponsables");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorResponsables = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los responsables asociados.");
                return;
            }
            var vinculos = await response.Content.ReadFromJsonAsync<List<MatriculaResponsableViewModel>>() ?? [];
            detalle.Responsables = vinculos.Where(v => v.IdMatricula == detalle.Matricula.IdMatricula).ToList();
            if (!User.HasPermission(WebPermissions.ResponsablesVer) || detalle.Responsables.Count == 0)
                return;

            using var responsablesResponse = await client.GetAsync("api/Responsables");
            if (!responsablesResponse.IsSuccessStatusCode)
            {
                detalle.ErrorResponsables = await ApiResponseHelper.ErrorMessageAsync(responsablesResponse, "Se muestran los identificadores; no se pudo cargar el directorio de responsables.");
                return;
            }
            var responsables = await responsablesResponse.Content.ReadFromJsonAsync<List<ResponsableViewModel>>() ?? [];
            var porId = responsables.ToDictionary(r => r.IdResponsable);
            foreach (var vinculo in detalle.Responsables)
                if (porId.TryGetValue(vinculo.IdResponsable, out var responsable))
                    vinculo.Responsable = responsable;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los responsables de la matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorResponsables = "No se pudieron cargar los datos asociados.";
        }
    }

    private async Task CargarDocumentosAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        if (!User.HasPermission(WebPermissions.DocumentosVer))
            return;

        try
        {
            using var response = await client.GetAsync("api/Documentos");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorDocumentos = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los documentos asociados.");
                return;
            }

            detalle.Documentos = (await response.Content.ReadFromJsonAsync<List<DocumentoViewModel>>() ?? [])
                .Where(documento => documento.IdMatricula == detalle.Matricula.IdMatricula)
                .OrderBy(documento => documento.IdTipoDocumento)
                .ToList();

            if (!User.HasPermission(WebPermissions.TiposDocumentoVer) || detalle.Documentos.Count == 0)
                return;

            using var tiposResponse = await client.GetAsync("api/TipoDocumentos");
            if (!tiposResponse.IsSuccessStatusCode)
            {
                detalle.ErrorDocumentos = await ApiResponseHelper.ErrorMessageAsync(tiposResponse, "Se muestran los identificadores de tipo; no se pudo cargar el catálogo.");
                return;
            }

            var tipos = await tiposResponse.Content.ReadFromJsonAsync<List<TipoDocumentoViewModel>>() ?? [];
            var nombres = tipos.ToDictionary(tipo => tipo.IdTipoDocumento, tipo => tipo.NombreDocumento);
            foreach (var documento in detalle.Documentos)
                documento.NombreTipoDocumento = nombres.GetValueOrDefault(documento.IdTipoDocumento);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar documentos de matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorDocumentos = "No se pudieron cargar los documentos asociados.";
        }
    }

    private async Task CargarCasasAsync(HttpClient client, MatriculaDetalleViewModel detalle)
    {
        if (!User.HasPermission(WebPermissions.NinosVer)) return;
        try
        {
            using var response = await client.GetAsync("api/Casas");
            if (!response.IsSuccessStatusCode)
            {
                detalle.ErrorCasas = await ApiResponseHelper.ErrorMessageAsync(response, "No se pudieron cargar los datos de vivienda.");
                return;
            }

            detalle.Casas = (await response.Content.ReadFromJsonAsync<List<CasaViewModel>>() ?? [])
                .Where(casa => casa.IdMatricula == detalle.Matricula.IdMatricula)
                .OrderBy(casa => casa.IdCasa)
                .ToList();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(exception, "No se pudieron cargar los datos de casa de la matrícula {IdMatricula}.", detalle.Matricula.IdMatricula);
            detalle.ErrorCasas = "No se pudieron cargar los datos de vivienda asociados.";
        }
    }

    private static object CrearPayload(MatriculaViewModel model) => new
    {
        FechaMatricula = model.FechaMatricula,
        model.IdNino,
        model.AreaCdi,
        model.Nivel,
        model.CuotaMensual,
        model.Observaciones
    };
}
