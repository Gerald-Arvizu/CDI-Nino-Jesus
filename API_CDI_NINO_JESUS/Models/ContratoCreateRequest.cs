namespace API_CDI_NINO_JESUS.Models;

public sealed class ContratoCreateRequest
{
    public int IdEmpleado { get; set; }
    public int IdCargo { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public int? PeriodoPruebaMeses { get; set; }
    public decimal? Salario { get; set; }
    public string? TipoContrato { get; set; }
    public string? Jornada { get; set; }
    public string? Estado { get; set; }
    public DateOnly? FechaFirma { get; set; }
    public string? Observaciones { get; set; }
}
