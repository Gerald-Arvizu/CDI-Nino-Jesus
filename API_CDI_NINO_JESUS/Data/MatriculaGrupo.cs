namespace API_CDI_NINO_JESUS.Data;

public sealed class MatriculaGrupo
{
    public int IdMatriculaGrupo { get; set; }
    public int IdMatricula { get; set; }
    public int IdGrupo { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; } = "VIGENTE";
    public string? Observaciones { get; set; }
    public DateTime CreadoEn { get; set; }
    public Grupo Grupo { get; set; } = null!;
    public Matricula Matricula { get; set; } = null!;
}
