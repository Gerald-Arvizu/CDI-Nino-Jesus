using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class SolicitudDependiente
{
    public int IdDependiente { get; set; }

    public int IdSolicitud { get; set; }

    public string NombreApellido { get; set; } = null!;

    public int? Edad { get; set; }

    public string? Parentesco { get; set; }

    public string? Ocupacion { get; set; }

    public virtual SolicitudEmpleo IdSolicitudNavigation { get; set; } = null!;
}
