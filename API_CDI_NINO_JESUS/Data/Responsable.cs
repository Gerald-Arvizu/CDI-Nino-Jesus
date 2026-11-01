using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Responsable
{
    public int IdResponsable { get; set; }

    public int? IdPersona { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public int? Edad { get; set; }

    public string? Cedula { get; set; }

    public string? Ocupacion { get; set; }

    public string? Escolaridad { get; set; }

    public string DireccionActual { get; set; } = null!;

    public string? TelefonoCasa { get; set; }

    public string? Celular { get; set; }

    public string? LugarTrabajo { get; set; }

    public string? TelefonoTrabajo { get; set; }

    public string? HorarioTrabajo { get; set; }

    public decimal? Salario { get; set; }

    public string? EstadoCivil { get; set; }

    public virtual Persona? IdPersonaNavigation { get; set; }

    public virtual ICollection<MatriculaResponsable> MatriculaResponsables { get; set; } = new List<MatriculaResponsable>();
}
