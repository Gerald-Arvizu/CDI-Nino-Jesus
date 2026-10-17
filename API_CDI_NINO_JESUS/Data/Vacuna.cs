using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Vacuna
{
    public int IdVacuna { get; set; }

    public string NombreVacuna { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<NinoVacuna> NinoVacunas { get; set; } = new List<NinoVacuna>();
}
