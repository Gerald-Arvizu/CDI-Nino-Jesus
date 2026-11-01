namespace API_CDI_NINO_JESUS.Data;

public sealed class AnioEscolar
{
    public int IdAnioEscolar { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public string Estado { get; set; } = "PLANIFICADO";
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
}
