using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Habito
{
    public int IdHabito { get; set; }

    public int IdNino { get; set; }

    public string? Apetito { get; set; }

    public string? Sueno { get; set; }

    public string? PreferenciaMusica { get; set; }

    public bool? SuccionDedo { get; set; }

    public bool? UsoChupete { get; set; }

    public bool? UsaColchon { get; set; }

    public bool? UsaAlmohada { get; set; }

    public bool? PresentaBerrinches { get; set; }

    public string? Comportamiento { get; set; }

    public string? TipoJuego { get; set; }

    public bool? ControlEsfinteres { get; set; }

    public string? Miedos { get; set; }

    public string? Observaciones { get; set; }

    public virtual Nino IdNinoNavigation { get; set; } = null!;
}
