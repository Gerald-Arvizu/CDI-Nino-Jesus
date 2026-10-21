namespace API_CDI_NINO_JESUS.DTOs;

public class FamiliarCreateDto
{
    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public int? Edad { get; set; }

    public string? Cedula { get; set; }

    public string? Escolaridad { get; set; }

    public string? Ocupacion { get; set; }

    public string? LugarTrabajo { get; set; }
}