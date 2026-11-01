using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class PersonaRetiro
{
    public int IdPersonaRetiro { get; set; }

    public int IdMatricula { get; set; }

    public int? IdPersona { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Parentesco { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? HorarioRetiro { get; set; }

    public bool EsAutorizada { get; set; }

    public string? Observaciones { get; set; }

    public virtual Matricula IdMatriculaNavigation { get; set; } = null!;

    public virtual Persona? IdPersonaNavigation { get; set; }
}
