using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class AsignacionDocenteIndexViewModel
{
    public List<NivelEducativoFormViewModel> Niveles { get; set; } = [];
    public List<AnioEscolarFormViewModel> Anios { get; set; } = [];
    public List<GrupoFormViewModel> Grupos { get; set; } = [];
    public List<DocenteElegibleViewModel> Docentes { get; set; } = [];
}

public sealed class NivelEducativoFormViewModel
{
    public int IdNivel { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Codigo { get; set; } = string.Empty;
    [StringLength(300)] public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class AnioEscolarFormViewModel
{
    public int IdAnioEscolar { get; set; }
    [Required, StringLength(20)] public string Codigo { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)] public DateOnly? FechaInicio { get; set; }
    [Required, DataType(DataType.Date)] public DateOnly? FechaFin { get; set; }
    [Required, RegularExpression("PLANIFICADO|VIGENTE|CERRADO")] public string Estado { get; set; } = "PLANIFICADO";
}

public sealed class GrupoFormViewModel
{
    public int IdGrupo { get; set; }
    [Range(1, int.MaxValue)] public int IdNivel { get; set; }
    [Range(1, int.MaxValue)] public int IdAnioEscolar { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Codigo { get; set; } = string.Empty;
    [StringLength(300)] public string? Descripcion { get; set; }
    public string Estado { get; set; } = "ACTIVO";
    public string? NivelNombre { get; set; }
    public string? AnioCodigo { get; set; }
    public string? DocenteNombre { get; set; }
    public int MatriculasAsignadas { get; set; }
}

public sealed class DocenteElegibleViewModel
{
    public int IdEmpleado { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
}

public sealed class MatriculaAsignableViewModel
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

public sealed class DocenteHistorialViewModel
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

public sealed class AsignacionGrupoDetalleViewModel
{
    public GrupoFormViewModel Grupo { get; set; } = new();
    public List<DocenteHistorialViewModel> HistorialDocentes { get; set; } = [];
    public List<MatriculaAsignableViewModel> Matriculas { get; set; } = [];
    public List<DocenteElegibleViewModel> DocentesDisponibles { get; set; } = [];
    public List<MatriculaAsignableViewModel> MatriculasDisponibles { get; set; } = [];
}

public sealed class MatriculaGrupoHistorialViewModel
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
    public List<DocenteHistorialViewModel> Docentes { get; set; } = [];
}

public sealed class HistorialAsignacionMatriculaViewModel
{
    public int IdMatricula { get; set; }
    public int IdNino { get; set; }
    public string NombreNino { get; set; } = string.Empty;
    public List<MatriculaGrupoHistorialViewModel> Historial { get; set; } = [];
}

public sealed class AsignarDocenteFormViewModel
{
    [Range(1, int.MaxValue)] public int IdEmpleado { get; set; }
    [Required, DataType(DataType.Date)] public DateOnly? FechaInicio { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}

public sealed class AsignarMatriculaGrupoFormViewModel
{
    [Range(1, int.MaxValue)] public int IdMatricula { get; set; }
    [Range(1, int.MaxValue)] public int IdGrupo { get; set; }
    [Required, DataType(DataType.Date)] public DateOnly? FechaInicio { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}
