namespace API_CDI_NINO_JESUS.Data;

public sealed class Grupo
{
    public int IdGrupo { get; set; }
    public int IdNivel { get; set; }
    public int IdAnioEscolar { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = "ACTIVO";
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public NivelEducativo Nivel { get; set; } = null!;
    public AnioEscolar AnioEscolar { get; set; } = null!;
    public ICollection<GrupoDocente> Docentes { get; set; } = new List<GrupoDocente>();
    public ICollection<MatriculaGrupo> Matriculas { get; set; } = new List<MatriculaGrupo>();
}
