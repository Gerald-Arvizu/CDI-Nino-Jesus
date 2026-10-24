using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class SolicitudEmpleo
{
    public int IdSolicitud { get; set; }

    public DateOnly FechaSolicitud { get; set; }

    public string NombresApellidos { get; set; } = null!;

    public string? LugarNacimiento { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Direccion { get; set; }

    public string? Cedula { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string? EstadoCivil { get; set; }

    public string? ProfesionOficio { get; set; }

    public string? NombreConyuge { get; set; }

    public string? OcupacionConyuge { get; set; }

    public string? LugarTrabajoConyuge { get; set; }

    public int IdCargo { get; set; }

    public string EstadoSolicitud { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual Cargo IdCargoNavigation { get; set; } = null!;

    public virtual ICollection<SolicitudDependiente> SolicitudDependientes { get; set; } = new List<SolicitudDependiente>();

    public virtual ICollection<SolicitudEscolaridad> SolicitudEscolaridads { get; set; } = new List<SolicitudEscolaridad>();

    public virtual ICollection<SolicitudExperienciaLaboral> SolicitudExperienciaLaborals { get; set; } = new List<SolicitudExperienciaLaboral>();
}
