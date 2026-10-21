using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public int? IdSolicitud { get; set; }

    public int IdCargo { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string? Cedula { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string? Direccion { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();

    public virtual Cargo IdCargoNavigation { get; set; } = null!;

    public virtual SolicitudEmpleo? IdSolicitudNavigation { get; set; }
}
