using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class NinoFamiliar
{
    public int IdNino { get; set; }

    public int IdFamiliar { get; set; }

    public string Parentesco { get; set; } = null!;

    public virtual Familiar IdFamiliarNavigation { get; set; } = null!;

    public virtual Nino IdNinoNavigation { get; set; } = null!;
}
