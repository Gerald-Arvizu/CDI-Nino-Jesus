using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.Data.PersonalGenerado;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Controllers;

[ApiController]
[Route("api/AsignacionDocente")]
[Authorize]
public sealed class AsignacionDocenteController : ControllerBase
{
    private readonly CdiNinoJesusContext _context;
    private readonly CdiPersonalContext _personal;

    public AsignacionDocenteController(CdiNinoJesusContext context, CdiPersonalContext personal)
    {
        _context = context;
        _personal = personal;
    }

    [HttpGet("niveles")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<NivelEducativoDto>>> Niveles(CancellationToken ct) =>
        Ok(await _context.NivelesEducativos.AsNoTracking().OrderBy(x => x.Nombre)
            .Select(x => new NivelEducativoDto { IdNivel = x.IdNivel, Nombre = x.Nombre, Codigo = x.Codigo, Descripcion = x.Descripcion, Activo = x.Activo })
            .ToListAsync(ct));

    [HttpPost("niveles")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<NivelEducativoDto>> CrearNivel(NivelEducativoDto dto, CancellationToken ct)
    {
        var entity = new NivelEducativo { Nombre = dto.Nombre.Trim(), Codigo = dto.Codigo.Trim(), Descripcion = dto.Descripcion?.Trim(), Activo = dto.Activo };
        _context.NivelesEducativos.Add(entity);
        var error = await GuardarAsync(ct);
        if (error is not null) return error;
        dto.IdNivel = entity.IdNivel;
        return CreatedAtAction(nameof(Niveles), new { id = entity.IdNivel }, dto);
    }

    [HttpPut("niveles/{id:int}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> ActualizarNivel(int id, NivelEducativoDto dto, CancellationToken ct)
    {
        var entity = await _context.NivelesEducativos.FindAsync([id], ct);
        if (entity is null) return NotFound(new { mensaje = "Nivel educativo no encontrado." });
        entity.Nombre = dto.Nombre.Trim(); entity.Codigo = dto.Codigo.Trim(); entity.Descripcion = dto.Descripcion?.Trim(); entity.Activo = dto.Activo; entity.ActualizadoEn = DateTime.Now;
        var error = await GuardarAsync(ct);
        return (IActionResult?)error ?? NoContent();
    }

    [HttpGet("anios-escolares")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<AnioEscolarDto>>> Anios(CancellationToken ct) =>
        Ok(await _context.AniosEscolares.AsNoTracking().OrderByDescending(x => x.FechaInicio)
            .Select(x => new AnioEscolarDto { IdAnioEscolar = x.IdAnioEscolar, Codigo = x.Codigo, FechaInicio = x.FechaInicio, FechaFin = x.FechaFin, Estado = x.Estado })
            .ToListAsync(ct));

    [HttpPost("anios-escolares")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<AnioEscolarDto>> CrearAnio(AnioEscolarDto dto, CancellationToken ct)
    {
        if (dto.FechaInicio >= dto.FechaFin) return BadRequest(new { mensaje = "La fecha de inicio debe ser anterior a la fecha de fin." });
        var entity = new AnioEscolar { Codigo = dto.Codigo.Trim(), FechaInicio = dto.FechaInicio, FechaFin = dto.FechaFin, Estado = dto.Estado };
        _context.AniosEscolares.Add(entity);
        var error = await GuardarAsync(ct);
        if (error is not null) return error;
        dto.IdAnioEscolar = entity.IdAnioEscolar;
        return CreatedAtAction(nameof(Anios), new { id = entity.IdAnioEscolar }, dto);
    }

    [HttpPut("anios-escolares/{id:int}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> ActualizarAnio(int id, AnioEscolarDto dto, CancellationToken ct)
    {
        var entity = await _context.AniosEscolares.FindAsync([id], ct);
        if (entity is null) return NotFound(new { mensaje = "Año escolar no encontrado." });
        if (dto.FechaInicio >= dto.FechaFin) return BadRequest(new { mensaje = "La fecha de inicio debe ser anterior a la fecha de fin." });
        if (await _context.Grupos.AnyAsync(g => g.IdAnioEscolar == id &&
            (g.Matriculas.Any(m => m.FechaInicio < dto.FechaInicio || m.FechaInicio > dto.FechaFin || !m.FechaFin.HasValue || m.FechaFin > dto.FechaFin) ||
             g.Docentes.Any(d => d.FechaInicio < dto.FechaInicio || d.FechaInicio > dto.FechaFin || !d.FechaFin.HasValue || d.FechaFin > dto.FechaFin)), ct))
            return Conflict(new { mensaje = "El rango escolar no puede excluir fechas de asignaciones históricas." });
        entity.Codigo = dto.Codigo.Trim(); entity.FechaInicio = dto.FechaInicio; entity.FechaFin = dto.FechaFin; entity.Estado = dto.Estado; entity.ActualizadoEn = DateTime.Now;
        var error = await GuardarAsync(ct);
        return (IActionResult?)error ?? NoContent();
    }

    [HttpGet("grupos")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<GrupoDto>>> Grupos(CancellationToken ct)
    {
        var groups = await _context.Grupos.AsNoTracking().Include(x => x.Nivel).Include(x => x.AnioEscolar)
            .OrderByDescending(x => x.AnioEscolar.FechaInicio).ThenBy(x => x.Nivel.Nombre).ThenBy(x => x.Nombre).ToListAsync(ct);
        var teacherAssignments = await _context.GrupoDocentes.AsNoTracking().Where(x => x.Estado == "VIGENTE").ToListAsync(ct);
        var employeeIds = teacherAssignments.Select(x => x.IdEmpleado).Distinct().ToArray();
        var teachers = await EligibleEmployeesQuery().Where(x => employeeIds.Contains(x.IdEmpleado))
            .Select(x => new { x.IdEmpleado, Nombre = x.Nombres + " " + x.Apellidos }).ToDictionaryAsync(x => x.IdEmpleado, x => x.Nombre, ct);
        var counts = await _context.MatriculaGrupos.AsNoTracking().Where(x => x.Estado == "VIGENTE")
            .GroupBy(x => x.IdGrupo).Select(g => new { IdGrupo = g.Key, Total = g.Count() }).ToDictionaryAsync(x => x.IdGrupo, x => x.Total, ct);
        return Ok(groups.Select(g => new GrupoDto
        {
            IdGrupo = g.IdGrupo, IdNivel = g.IdNivel, IdAnioEscolar = g.IdAnioEscolar,
            Nombre = g.Nombre, Codigo = g.Codigo, Descripcion = g.Descripcion, Estado = g.Estado,
            NivelNombre = g.Nivel.Nombre, AnioCodigo = g.AnioEscolar.Codigo,
            DocenteNombre = teacherAssignments.FirstOrDefault(t => t.IdGrupo == g.IdGrupo) is { } a && teachers.TryGetValue(a.IdEmpleado, out var name) ? name : null,
            MatriculasAsignadas = counts.GetValueOrDefault(g.IdGrupo)
        }));
    }

    [HttpPost("grupos")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<ActionResult<GrupoDto>> CrearGrupo(GrupoDto dto, CancellationToken ct)
    {
        if (!await _context.NivelesEducativos.AnyAsync(x => x.IdNivel == dto.IdNivel && x.Activo, ct)) return BadRequest(new { mensaje = "Seleccione un nivel educativo activo." });
        if (!await _context.AniosEscolares.AnyAsync(x => x.IdAnioEscolar == dto.IdAnioEscolar && x.Estado != "CERRADO", ct)) return BadRequest(new { mensaje = "Seleccione un año escolar abierto o planificado." });
        var entity = new Grupo { IdNivel = dto.IdNivel, IdAnioEscolar = dto.IdAnioEscolar, Nombre = dto.Nombre.Trim(), Codigo = dto.Codigo.Trim(), Descripcion = dto.Descripcion?.Trim(), Estado = dto.Estado };
        _context.Grupos.Add(entity);
        var error = await GuardarAsync(ct);
        if (error is not null) return error;
        dto.IdGrupo = entity.IdGrupo;
        return CreatedAtAction(nameof(Grupos), new { id = entity.IdGrupo }, dto);
    }

    [HttpPut("grupos/{id:int}")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> ActualizarGrupo(int id, GrupoDto dto, CancellationToken ct)
    {
        var entity = await _context.Grupos.FindAsync([id], ct);
        if (entity is null) return NotFound(new { mensaje = "Grupo no encontrado." });
        if (!await _context.NivelesEducativos.AnyAsync(x => x.IdNivel == dto.IdNivel && (x.Activo || x.IdNivel == entity.IdNivel), ct)) return BadRequest(new { mensaje = "Seleccione un nivel educativo activo." });
        if (!await _context.AniosEscolares.AnyAsync(x => x.IdAnioEscolar == dto.IdAnioEscolar && (x.Estado != "CERRADO" || x.IdAnioEscolar == entity.IdAnioEscolar), ct)) return BadRequest(new { mensaje = "Seleccione un año escolar no cerrado." });
        var hasHistory = await _context.MatriculaGrupos.AnyAsync(x => x.IdGrupo == id, ct) || await _context.GrupoDocentes.AnyAsync(x => x.IdGrupo == id, ct);
        if (hasHistory && (entity.IdNivel != dto.IdNivel || entity.IdAnioEscolar != dto.IdAnioEscolar || entity.Codigo != dto.Codigo.Trim() || entity.Nombre != dto.Nombre.Trim()))
            return Conflict(new { mensaje = "No se puede cambiar el nivel, año, nombre o código de un grupo con historial; ajuste solo su descripción o estado y cree otro grupo para una estructura nueva." });
        entity.IdNivel = dto.IdNivel; entity.IdAnioEscolar = dto.IdAnioEscolar; entity.Nombre = dto.Nombre.Trim(); entity.Codigo = dto.Codigo.Trim(); entity.Descripcion = dto.Descripcion?.Trim(); entity.Estado = dto.Estado; entity.ActualizadoEn = DateTime.Now;
        var error = await GuardarAsync(ct);
        return (IActionResult?)error ?? NoContent();
    }

    [HttpGet("docentes-elegibles")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<DocenteElegibleDto>>> DocentesElegibles(CancellationToken ct) =>
        Ok(await EligibleEmployeesQuery().OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres)
            .Select(x => new DocenteElegibleDto { IdEmpleado = x.IdEmpleado, NombreCompleto = x.Nombres + " " + x.Apellidos, Cargo = x.IdCargoNavigation.NombreCargo })
            .ToListAsync(ct));

    [HttpGet("matriculas-elegibles")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<MatriculaAsignableDto>>> MatriculasElegibles(CancellationToken ct)
    {
        var query = await _context.Matriculas.AsNoTracking().Include(x => x.IdNinoNavigation)
            .Where(x => x.Estado == Matricula.EstadoVigente)
            .OrderBy(x => x.IdNinoNavigation.ApellidoNino).ThenBy(x => x.IdNinoNavigation.NombreNino)
            .Select(x => new MatriculaAsignableDto { IdMatricula = x.IdMatricula, IdNino = x.IdNino, NombreNino = x.IdNinoNavigation.NombreNino + " " + x.IdNinoNavigation.ApellidoNino, FechaMatricula = x.FechaMatricula, Estado = x.Estado })
            .ToListAsync(ct);
        var currentAssignments = await _context.MatriculaGrupos.AsNoTracking().Include(x => x.Grupo)
            .Where(x => x.Estado == "VIGENTE").ToDictionaryAsync(x => x.IdMatricula, x => x.Grupo.Nombre, ct);
        foreach (var item in query) item.GrupoActual = currentAssignments.GetValueOrDefault(item.IdMatricula);
        return Ok(query);
    }

    [HttpGet("grupos/{id:int}/detalle")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<AsignacionGrupoDetalleDto>> DetalleGrupo(int id, CancellationToken ct)
    {
        var group = await _context.Grupos.AsNoTracking().Include(x => x.Nivel).Include(x => x.AnioEscolar).FirstOrDefaultAsync(x => x.IdGrupo == id, ct);
        if (group is null) return NotFound();
        var teacherRows = await _context.GrupoDocentes.AsNoTracking().Where(x => x.IdGrupo == id).OrderByDescending(x => x.FechaInicio).ToListAsync(ct);
        var employeeIds = teacherRows.Select(x => x.IdEmpleado).Distinct().ToArray();
        var employees = await _personal.Empleados.AsNoTracking().Include(x => x.IdCargoNavigation).Where(x => employeeIds.Contains(x.IdEmpleado))
            .Select(x => new { x.IdEmpleado, Nombre = x.Nombres + " " + x.Apellidos, Cargo = x.IdCargoNavigation.NombreCargo }).ToDictionaryAsync(x => x.IdEmpleado, ct);
        var studentRows = await _context.MatriculaGrupos.AsNoTracking().Include(x => x.Matricula).ThenInclude(x => x.IdNinoNavigation)
            .Where(x => x.IdGrupo == id).OrderByDescending(x => x.FechaInicio).ToListAsync(ct);
        var dto = new AsignacionGrupoDetalleDto
        {
            Grupo = new GrupoDto { IdGrupo = group.IdGrupo, IdNivel = group.IdNivel, IdAnioEscolar = group.IdAnioEscolar, Nombre = group.Nombre, Codigo = group.Codigo, Estado = group.Estado, NivelNombre = group.Nivel.Nombre, AnioCodigo = group.AnioEscolar.Codigo },
            HistorialDocentes = teacherRows.Select(x => new DocenteHistorialDto { IdGrupoDocente = x.IdGrupoDocente, IdEmpleado = x.IdEmpleado, NombreCompleto = employees.GetValueOrDefault(x.IdEmpleado)?.Nombre ?? $"Empleado #{x.IdEmpleado}", Cargo = employees.GetValueOrDefault(x.IdEmpleado)?.Cargo ?? "Cargo no disponible", FechaInicio = x.FechaInicio, FechaFin = x.FechaFin, Estado = x.Estado, Observaciones = x.Observaciones }).ToList(),
            Matriculas = studentRows.Select(x => new MatriculaAsignableDto { IdMatricula = x.IdMatricula, IdNino = x.Matricula.IdNino, NombreNino = x.Matricula.IdNinoNavigation.NombreNino + " " + x.Matricula.IdNinoNavigation.ApellidoNino, FechaMatricula = x.Matricula.FechaMatricula, Estado = x.Estado, GrupoActual = x.Grupo.Nombre, FechaInicioAsignacion = x.FechaInicio, FechaFinAsignacion = x.FechaFin }).ToList()
        };
        return Ok(dto);
    }

    [HttpPost("grupos/{id:int}/docente")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> AsignarDocente(int id, AsignarDocenteDto dto, CancellationToken ct)
    {
        var group = await _context.Grupos.Include(x => x.AnioEscolar).FirstOrDefaultAsync(x => x.IdGrupo == id, ct);
        if (group is null) return NotFound(new { mensaje = "Grupo no encontrado." });
        if (group.Estado != "ACTIVO" || group.AnioEscolar.Estado == "CERRADO") return Conflict(new { mensaje = "El grupo o el año escolar no admite nuevas asignaciones." });
        var start = dto.FechaInicio == default ? DateOnly.FromDateTime(DateTime.Today) : dto.FechaInicio;
        if (start < group.AnioEscolar.FechaInicio || start > group.AnioEscolar.FechaFin) return BadRequest(new { mensaje = "La fecha de asignación debe quedar dentro del año escolar." });
        var eligible = await EligibleEmployeesQuery().AnyAsync(x => x.IdEmpleado == dto.IdEmpleado, ct);
        if (!eligible) return BadRequest(new { mensaje = "El empleado debe estar Activo, tener cargo activo y ocupar exactamente el cargo Maestro o Maestro coordinador." });
        var current = await _context.GrupoDocentes.Include(x => x.Grupo).ThenInclude(x => x.AnioEscolar)
            .FirstOrDefaultAsync(x => x.IdGrupo == id && x.Estado == "VIGENTE", ct);
        if (current?.IdEmpleado == dto.IdEmpleado) return Conflict(new { mensaje = "Ese docente ya es responsable vigente del grupo." });
        if (current is not null && start <= current.FechaInicio) return Conflict(new { mensaje = "La fecha nueva debe ser posterior al inicio de la asignación vigente para preservar el historial." });
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        if (current is not null)
        {
            current.Estado = "CERRADA";
            current.FechaFin = Min(start.AddDays(-1), current.Grupo.AnioEscolar.FechaFin);
        }
        _context.GrupoDocentes.Add(new GrupoDocente { IdGrupo = id, IdEmpleado = dto.IdEmpleado, FechaInicio = start, Estado = "VIGENTE", Observaciones = dto.Observaciones?.Trim() });
        try { await _context.SaveChangesAsync(ct); await transaction.CommitAsync(ct); }
        catch (DbUpdateException) { await transaction.RollbackAsync(ct); return Conflict(new { mensaje = "La asignación docente entra en conflicto con una restricción o cambió concurrentemente. Recargue el grupo." }); }
        return NoContent();
    }

    [HttpPost("matriculas/{id:int}/grupo")]
    [Authorize(Policy = ApiPermissions.MatriculasGestionar)]
    public async Task<IActionResult> AsignarMatricula(int id, AsignarMatriculaGrupoDto dto, CancellationToken ct)
    {
        if (dto.IdMatricula != id) return BadRequest(new { mensaje = "La matrícula de la ruta y del contenido no coinciden." });
        var matricula = await _context.Matriculas.FirstOrDefaultAsync(x => x.IdMatricula == id, ct);
        if (matricula is null) return NotFound(new { mensaje = "Matrícula no encontrada." });
        if (matricula.Estado is not (Matricula.EstadoVigente or Matricula.EstadoCerrada)) return Conflict(new { mensaje = "Solo se pueden asignar matrículas vigentes o históricas cerradas." });
        var group = await _context.Grupos.Include(x => x.AnioEscolar).FirstOrDefaultAsync(x => x.IdGrupo == dto.IdGrupo, ct);
        if (group is null) return BadRequest(new { mensaje = "Grupo no encontrado." });
        if (group.Estado != "ACTIVO" || group.AnioEscolar.Estado == "CERRADO") return Conflict(new { mensaje = "El grupo o el año escolar está cerrado para nuevas asignaciones." });
        var start = dto.FechaInicio == default ? DateOnly.FromDateTime(DateTime.Today) : dto.FechaInicio;
        if (start < group.AnioEscolar.FechaInicio || start > group.AnioEscolar.FechaFin || start < matricula.FechaMatricula || (matricula.FechaFin.HasValue && start > matricula.FechaFin))
            return BadRequest(new { mensaje = "La fecha de asignación debe estar dentro del año escolar y del período de la matrícula." });
        var current = await _context.MatriculaGrupos.Include(x => x.Grupo).ThenInclude(x => x.AnioEscolar)
            .FirstOrDefaultAsync(x => x.IdMatricula == id && x.Estado == "VIGENTE", ct);
        if (current?.IdGrupo == dto.IdGrupo) return Conflict(new { mensaje = "La matrícula ya está asignada actualmente a ese grupo." });
        if (current is not null && start <= current.FechaInicio) return Conflict(new { mensaje = "La fecha nueva debe ser posterior al inicio de la asignación vigente." });
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        if (current is not null)
        {
            current.Estado = "CERRADA";
            current.FechaFin = Min(start.AddDays(-1), current.Grupo.AnioEscolar.FechaFin);
        }
        _context.MatriculaGrupos.Add(new MatriculaGrupo { IdMatricula = id, IdGrupo = dto.IdGrupo, FechaInicio = start, Estado = "VIGENTE", Observaciones = dto.Observaciones?.Trim() });
        try { await _context.SaveChangesAsync(ct); await transaction.CommitAsync(ct); }
        catch (DbUpdateException) { await transaction.RollbackAsync(ct); return Conflict(new { mensaje = "La asignación del grupo entra en conflicto con una restricción o cambió concurrentemente. Recargue la matrícula." }); }
        return NoContent();
    }

    [HttpGet("matriculas/{id:int}/historial-grupos")]
    [Authorize(Policy = ApiPermissions.MatriculasVer)]
    public async Task<ActionResult<IEnumerable<MatriculaGrupoHistorialDto>>> HistorialMatricula(int id, CancellationToken ct)
    {
        if (!await _context.Matriculas.AnyAsync(x => x.IdMatricula == id, ct)) return NotFound();
        var rows = await _context.MatriculaGrupos.AsNoTracking().Include(x => x.Grupo).ThenInclude(x => x.Nivel)
            .Include(x => x.Grupo).ThenInclude(x => x.AnioEscolar).Where(x => x.IdMatricula == id)
            .OrderByDescending(x => x.FechaInicio).ToListAsync(ct);
        var groupIds = rows.Select(x => x.IdGrupo).Distinct().ToArray();
        var teacherRows = await _context.GrupoDocentes.AsNoTracking().Where(x => groupIds.Contains(x.IdGrupo)).ToListAsync(ct);
        var employeeIds = teacherRows.Select(x => x.IdEmpleado).Distinct().ToArray();
        var employees = await _personal.Empleados.AsNoTracking().Include(x => x.IdCargoNavigation).Where(x => employeeIds.Contains(x.IdEmpleado))
            .Select(x => new { x.IdEmpleado, Nombre = x.Nombres + " " + x.Apellidos, Cargo = x.IdCargoNavigation.NombreCargo }).ToDictionaryAsync(x => x.IdEmpleado, ct);
        var history = rows.Select(row => new MatriculaGrupoHistorialDto
        {
            IdMatriculaGrupo = row.IdMatriculaGrupo, IdGrupo = row.IdGrupo, Grupo = row.Grupo.Nombre,
            Nivel = row.Grupo.Nivel.Nombre, AnioEscolar = row.Grupo.AnioEscolar.Codigo,
            FechaInicio = row.FechaInicio, FechaFin = row.FechaFin, Estado = row.Estado, Observaciones = row.Observaciones,
            Docentes = teacherRows.Where(t => t.IdGrupo == row.IdGrupo && t.FechaInicio <= (row.FechaFin ?? DateOnly.MaxValue) && (!t.FechaFin.HasValue || t.FechaFin.Value >= row.FechaInicio))
                .Select(t => new DocenteHistorialDto { IdGrupoDocente = t.IdGrupoDocente, IdEmpleado = t.IdEmpleado, NombreCompleto = employees.GetValueOrDefault(t.IdEmpleado)?.Nombre ?? $"Empleado #{t.IdEmpleado}", Cargo = employees.GetValueOrDefault(t.IdEmpleado)?.Cargo ?? "Cargo no disponible", FechaInicio = t.FechaInicio, FechaFin = t.FechaFin, Estado = t.Estado, Observaciones = t.Observaciones })
                .OrderByDescending(t => t.FechaInicio).ToList()
        }).ToList();
        return Ok(history);
    }

    private IQueryable<Empleado> EligibleEmployeesQuery() => _personal.Empleados.AsNoTracking()
        .Include(x => x.IdCargoNavigation)
        .Where(x => x.Estado == "Activo" && x.IdCargoNavigation.Activo &&
            (x.IdCargoNavigation.NombreCargo == "Maestro" || x.IdCargoNavigation.NombreCargo == "Maestro coordinador"));

    private static DateOnly Min(DateOnly left, DateOnly right) => left < right ? left : right;

    private async Task<ObjectResult?> GuardarAsync(CancellationToken ct)
    {
        try { await _context.SaveChangesAsync(ct); return null; }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo guardar porque existe un código o nombre duplicado, o una relación ya no es válida." }); }
    }
}
