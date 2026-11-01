using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class ContactoEmergencium
{
    public int IdContacto { get; set; }

    public int IdMatricula { get; set; }

    public int? IdPersona { get; set; }

    public string NombreContacto { get; set; } = null!;

    public string ApellidoContacto { get; set; } = null!;

    public string Parentesco { get; set; } = null!;

    public string? Celular { get; set; }

    public string? Direccion { get; set; }

    public bool EsContactoPrincipal { get; set; }

    public virtual Matricula? IdMatriculaNavigation { get; set; }

    public virtual Persona? IdPersonaNavigation { get; set; }
}
