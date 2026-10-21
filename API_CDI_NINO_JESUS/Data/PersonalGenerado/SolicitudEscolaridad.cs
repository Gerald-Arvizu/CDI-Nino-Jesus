using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class SolicitudEscolaridad
{
    public int IdEscolaridad { get; set; }

    public int IdSolicitud { get; set; }

    public string Nivel { get; set; } = null!;

    public string? CentroEstudio { get; set; }

    public string? GradoAnioAprobado { get; set; }

    public string? TitulosObtenidos { get; set; }

    public virtual SolicitudEmpleo IdSolicitudNavigation { get; set; } = null!;
}
