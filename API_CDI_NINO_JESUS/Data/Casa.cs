using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Casa
{
    public int IdCasa { get; set; }

    public int IdMatricula { get; set; }

    public string TipoCasa { get; set; } = null!;

    public string TituloPropiedad { get; set; } = null!;

    public string EstadoCasa { get; set; } = null!;

    public virtual Matricula IdMatriculaNavigation { get; set; } = null!;
}
