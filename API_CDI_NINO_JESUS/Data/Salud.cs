using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Salud
{
    public int IdSalud { get; set; }

    public int IdNino { get; set; }

    public string? NacimientoTermino { get; set; }

    public string? TipoParto { get; set; }

    public bool? LloroAlNacer { get; set; }

    public string? Enfermedades { get; set; }

    public bool? Alergias { get; set; }

    public string? TipoAlergia { get; set; }

    public bool? Discapacidad { get; set; }

    public string? TipoDiscapacidad { get; set; }

    public string? CuidadosEnfermedad { get; set; }

    public string? Observaciones { get; set; }

    public virtual Nino IdNinoNavigation { get; set; } = null!;
}
