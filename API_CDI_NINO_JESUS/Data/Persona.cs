using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

/// <summary>
/// Identidad común reutilizable por los perfiles y relaciones del expediente.
/// Los perfiles heredados conservan sus columnas antiguas durante la transición.
/// </summary>
public partial class Persona
{
    public int IdPersona { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string? TipoDocumento { get; set; }

    public string? NumeroDocumento { get; set; }

    public string? TelefonoPrincipal { get; set; }

    public string? DireccionPrincipal { get; set; }

    public virtual Responsable? Responsable { get; set; }

    public virtual Familiar? Familiar { get; set; }

    public virtual ICollection<ContactoEmergencium> ContactosEmergencia { get; set; } = new List<ContactoEmergencium>();

    public virtual ICollection<PersonaRetiro> AutorizacionesRetiro { get; set; } = new List<PersonaRetiro>();
}
