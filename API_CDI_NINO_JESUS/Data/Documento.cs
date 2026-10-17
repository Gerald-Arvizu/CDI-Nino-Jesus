using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Documento
{
    public int IdDocumento { get; set; }

    public int IdMatricula { get; set; }

    public int IdTipoDocumento { get; set; }

    public bool Entregado { get; set; }

    public DateOnly? FechaEntrega { get; set; }

    public string? Observacion { get; set; }

    public virtual Matricula IdMatriculaNavigation { get; set; } = null!;

    public virtual TipoDocumento IdTipoDocumentoNavigation { get; set; } = null!;
}
