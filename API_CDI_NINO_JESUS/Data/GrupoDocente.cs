namespace API_CDI_NINO_JESUS.Data;

public sealed class GrupoDocente
{
    public int IdGrupoDocente { get; set; }
    public int IdGrupo { get; set; }
    public int IdEmpleado { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; } = "VIGENTE";
    public string? Observaciones { get; set; }
    public DateTime CreadoEn { get; set; }
    public Grupo Grupo { get; set; } = null!;
}
