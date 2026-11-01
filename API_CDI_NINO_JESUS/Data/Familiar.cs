using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Familiar
{
    public int IdFamiliar { get; set; }

    public int? IdPersona { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public int? Edad { get; set; }

    public string? Cedula { get; set; }

    public string? Escolaridad { get; set; }

    public string? Ocupacion { get; set; }

    public string? LugarTrabajo { get; set; }

    public virtual Persona? IdPersonaNavigation { get; set; }

    public virtual ICollection<NinoFamiliar> NinoFamiliars { get; set; } = new List<NinoFamiliar>();
}
