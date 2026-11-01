using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class NinoVacuna
{
    public int IdNinoVacuna { get; set; }

    public int IdNino { get; set; }

    public int IdVacuna { get; set; }

    public int NumeroDosis { get; set; } = 1;

    public bool Aplicada { get; set; }

    public DateOnly? FechaAplicacion { get; set; }

    public string? Observacion { get; set; }

    public virtual Nino IdNinoNavigation { get; set; } = null!;

    public virtual Vacuna IdVacunaNavigation { get; set; } = null!;
}
