using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class SolicitudExperienciaLaboral
{
    public int IdExperiencia { get; set; }

    public int IdSolicitud { get; set; }

    public string NombreCentroInstitucion { get; set; } = null!;

    public string? TiempoTrabajado { get; set; }

    public string? CargoDesempenado { get; set; }

    public string? RazonRetiroDespido { get; set; }

    public virtual SolicitudEmpleo IdSolicitudNavigation { get; set; } = null!;
}
