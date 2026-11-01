namespace API_CDI_NINO_JESUS.Data;

public sealed class NivelEducativo
{
    public int IdNivel { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
}
