using System.ComponentModel.DataAnnotations;

namespace API_CDI_NINO_JESUS.DTOs;

public sealed class NivelEducativoDto
{
    public int IdNivel { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Codigo { get; set; } = string.Empty;
    [StringLength(300)] public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class AnioEscolarDto
{
    public int IdAnioEscolar { get; set; }
    [Required, StringLength(20)] public string Codigo { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    [Required, RegularExpression("PLANIFICADO|VIGENTE|CERRADO")] public string Estado { get; set; } = "PLANIFICADO";
}

public sealed class GrupoDto
{
    public int IdGrupo { get; set; }
    [Range(1, int.MaxValue)] public int IdNivel { get; set; }
    [Range(1, int.MaxValue)] public int IdAnioEscolar { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Codigo { get; set; } = string.Empty;
    [StringLength(300)] public string? Descripcion { get; set; }
    [Required, RegularExpression("ACTIVO|INACTIVO")] public string Estado { get; set; } = "ACTIVO";
    public string? NivelNombre { get; set; }
    public string? AnioCodigo { get; set; }
    public string? DocenteNombre { get; set; }
    public int MatriculasAsignadas { get; set; }
}

public sealed class AsignarDocenteDto
{
    [Range(1, int.MaxValue)] public int IdEmpleado { get; set; }
    public DateOnly FechaInicio { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}

public sealed class AsignarMatriculaGrupoDto
{
    [Range(1, int.MaxValue)] public int IdMatricula { get; set; }
    [Range(1, int.MaxValue)] public int IdGrupo { get; set; }
    public DateOnly FechaInicio { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}

public sealed class DocenteElegibleDto
{
    public int IdEmpleado { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
}

public sealed class MatriculaAsignableDto
{
    public int IdMatricula { get; set; }
    public int IdNino { get; set; }
    public string NombreNino { get; set; } = string.Empty;
    public DateOnly FechaMatricula { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? GrupoActual { get; set; }
    public DateOnly? FechaInicioAsignacion { get; set; }
    public DateOnly? FechaFinAsignacion { get; set; }
}

public sealed class AsignacionGrupoDetalleDto
{
    public GrupoDto Grupo { get; set; } = new();
    public List<DocenteHistorialDto> HistorialDocentes { get; set; } = [];
    public List<MatriculaAsignableDto> Matriculas { get; set; } = [];
}

public sealed class DocenteHistorialDto
{
    public int IdGrupoDocente { get; set; }
    public int IdEmpleado { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

public sealed class MatriculaGrupoHistorialDto
{
    public int IdMatriculaGrupo { get; set; }
    public int IdGrupo { get; set; }
    public string Grupo { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public string AnioEscolar { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public List<DocenteHistorialDto> Docentes { get; set; } = [];
}
