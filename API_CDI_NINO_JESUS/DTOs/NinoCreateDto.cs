namespace API_CDI_NINO_JESUS.DTOs;

public class NinoCreateDto
{
    public string NombreNino { get; set; } = null!;

    public string ApellidoNino { get; set; } = null!;

    public string? NombreConocido { get; set; }

    public string LugarNacimiento { get; set; } = null!;

    public string? DepartamentoNacimiento { get; set; }

    public string? MunicipioNacimiento { get; set; }

    public DateOnly FechaNacimiento { get; set; }

    public string Direccion { get; set; } = null!;

    public bool TieneHermanos { get; set; }

    public int? HermanosMenores7 { get; set; }

    public int? HermanosMayores7 { get; set; }

    public bool Activo { get; set; }
}