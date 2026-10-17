using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class MatriculaResponsable
{
    public int IdMatricula { get; set; }

    public int IdResponsable { get; set; }

    public string Parentesco { get; set; } = null!;

    public virtual Matricula IdMatriculaNavigation { get; set; } = null!;

    public virtual Responsable IdResponsableNavigation { get; set; } = null!;
}
