using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class Contrato
{
    public int IdContrato { get; set; }

    public int IdEmpleado { get; set; }

    public int IdCargo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public int? PeriodoPruebaMeses { get; set; }

    public decimal? Salario { get; set; }

    public string? TipoContrato { get; set; }

    public string? Jornada { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly? FechaFirma { get; set; }

    public string? Observaciones { get; set; }

    public virtual Cargo IdCargoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
