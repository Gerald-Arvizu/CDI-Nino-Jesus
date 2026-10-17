using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class TipoDocumento
{
    public int IdTipoDocumento { get; set; }

    public string NombreDocumento { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Obligatorio { get; set; }

    public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();
}
