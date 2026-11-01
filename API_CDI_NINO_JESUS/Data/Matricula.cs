using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Matricula
{
    public const string EstadoPorClasificar = "POR_CLASIFICAR";
    public const string EstadoVigente = "VIGENTE";
    public const string EstadoCerrada = "CERRADA";
    public const string EstadoAnulada = "ANULADA";

    public int IdMatricula { get; set; }

    public DateOnly FechaMatricula { get; set; }

    public int IdNino { get; set; }

    public string? AreaCdi { get; set; }

    public string? Nivel { get; set; }

    public decimal? CuotaMensual { get; set; }

    public string? Observaciones { get; set; }

    public string Estado { get; set; } = EstadoPorClasificar;

    public DateOnly? FechaFin { get; set; }

    public string? MotivoCierre { get; set; }

    public virtual Casa? Casa { get; set; }

    public virtual ICollection<ContactoEmergencium> ContactoEmergencia { get; set; } = new List<ContactoEmergencium>();

    public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();

    public virtual Nino IdNinoNavigation { get; set; } = null!;

    public virtual ICollection<MatriculaResponsable> MatriculaResponsables { get; set; } = new List<MatriculaResponsable>();

    public virtual ICollection<PersonaRetiro> PersonaRetiros { get; set; } = new List<PersonaRetiro>();

    public virtual ICollection<MatriculaGrupo> Grupos { get; set; } = new List<MatriculaGrupo>();
}
