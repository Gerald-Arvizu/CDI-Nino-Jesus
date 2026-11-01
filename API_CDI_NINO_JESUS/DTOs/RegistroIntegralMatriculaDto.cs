using System.ComponentModel.DataAnnotations;

namespace API_CDI_NINO_JESUS.DTOs;

public sealed class RegistroIntegralMatriculaRequest
{
    [Required]
    public NinoSeleccionDto Nino { get; set; } = new();

    [Required]
    public MatriculaRegistroDto Matricula { get; set; } = new();

    public int? IdMatriculaVigenteACerrar { get; set; }
    public bool ConfirmarCierreMatriculaVigente { get; set; }
    public DateOnly? FechaFinMatriculaAnterior { get; set; }

    public List<MatriculaLegadaResolucionDto> MatriculasLegadas { get; set; } = [];
    public List<PersonaReferenciaDto> Personas { get; set; } = [];
    public List<ResponsableRegistroDto> Responsables { get; set; } = [];
    public List<FamiliarRegistroDto> Familiares { get; set; } = [];
    public List<ContactoEmergenciaRegistroDto> ContactosEmergencia { get; set; } = [];
    public List<PersonaRetiroRegistroDto> PersonasAutorizadas { get; set; } = [];
    public SaludRegistroDto? Salud { get; set; }
    public HabitoRegistroDto? Habitos { get; set; }
    public List<DosisVacunaRegistroDto> DosisVacunas { get; set; } = [];
    public List<DocumentoRegistroDto> Documentos { get; set; } = [];
    public CasaRegistroDto? Casa { get; set; }
}

public sealed class NinoSeleccionDto
{
    public int? IdNino { get; set; }
    public NinoCreateDto? Nuevo { get; set; }
}

public sealed class MatriculaRegistroDto
{
    [Required]
    public DateOnly? FechaMatricula { get; set; }
    [StringLength(50)]
    public string? AreaCdi { get; set; }
    [StringLength(50)]
    public string? Nivel { get; set; }
    [Range(0, 999999999)]
    public decimal? CuotaMensual { get; set; }
    public string? Observaciones { get; set; }
}

public sealed class MatriculaLegadaResolucionDto
{
    [Range(1, int.MaxValue)]
    public int IdMatricula { get; set; }
    [Required]
    public string EstadoFinal { get; set; } = MatriculaEstado.Cerrada;
    [Required]
    public DateOnly? FechaFin { get; set; }
    [Required]
    public bool Confirmar { get; set; }
    [StringLength(300)]
    public string? Motivo { get; set; }
}

public sealed class PersonaReferenciaDto
{
    [Required]
    [StringLength(40)]
    public string Referencia { get; set; } = string.Empty;
    public int? IdPersona { get; set; }
    public PersonaCreateDto? Nueva { get; set; }
}

public sealed class PersonaCreateDto
{
    [Required, StringLength(100)]
    public string Nombres { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;
    [StringLength(30)]
    public string? TipoDocumento { get; set; }
    [StringLength(30)]
    public string? NumeroDocumento { get; set; }
    [StringLength(20)]
    public string? TelefonoPrincipal { get; set; }
    public string? DireccionPrincipal { get; set; }
}

public sealed class ResponsableRegistroDto
{
    [Required, StringLength(40)]
    public string Persona { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Parentesco { get; set; } = string.Empty;
    public ResponsablePerfilRegistroDto Perfil { get; set; } = new();
}

public sealed class ResponsablePerfilRegistroDto
{
    public int? Edad { get; set; }
    [StringLength(100)] public string? Ocupacion { get; set; }
    [StringLength(100)] public string? Escolaridad { get; set; }
    [StringLength(100)] public string? LugarTrabajo { get; set; }
    [StringLength(100)] public string? TelefonoTrabajo { get; set; }
    [StringLength(100)] public string? HorarioTrabajo { get; set; }
    public decimal? Salario { get; set; }
    [StringLength(50)] public string? EstadoCivil { get; set; }
}

public sealed class FamiliarRegistroDto
{
    [Required, StringLength(40)]
    public string Persona { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string Parentesco { get; set; } = string.Empty;
    public FamiliarPerfilRegistroDto Perfil { get; set; } = new();
}

public sealed class FamiliarPerfilRegistroDto
{
    public int? Edad { get; set; }
    [StringLength(100)] public string? Escolaridad { get; set; }
    [StringLength(100)] public string? Ocupacion { get; set; }
    [StringLength(100)] public string? LugarTrabajo { get; set; }
}

public sealed class ContactoEmergenciaRegistroDto
{
    [Required, StringLength(40)] public string Persona { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Parentesco { get; set; } = string.Empty;
    public bool EsPrincipal { get; set; }
}

public sealed class PersonaRetiroRegistroDto
{
    [Required, StringLength(40)] public string Persona { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Parentesco { get; set; } = string.Empty;
    [StringLength(100)] public string? HorarioRetiro { get; set; }
    public bool EsAutorizada { get; set; } = true;
    [StringLength(300)] public string? Observaciones { get; set; }
}

public sealed class SaludRegistroDto
{
    [StringLength(20)] public string? NacimientoTermino { get; set; }
    [StringLength(50)] public string? TipoParto { get; set; }
    public bool? LloroAlNacer { get; set; }
    public string? Enfermedades { get; set; }
    public bool? Alergias { get; set; }
    [StringLength(150)] public string? TipoAlergia { get; set; }
    public bool? Discapacidad { get; set; }
    [StringLength(150)] public string? TipoDiscapacidad { get; set; }
    public string? CuidadosEnfermedad { get; set; }
    public string? Observaciones { get; set; }
}

public sealed class HabitoRegistroDto
{
    [StringLength(50)] public string? Apetito { get; set; }
    [StringLength(50)] public string? Sueno { get; set; }
    [StringLength(50)] public string? PreferenciaMusica { get; set; }
    public bool? SuccionDedo { get; set; }
    public bool? UsoChupete { get; set; }
    public bool? UsaColchon { get; set; }
    public bool? UsaAlmohada { get; set; }
    public bool? PresentaBerrinches { get; set; }
    [StringLength(50)] public string? Comportamiento { get; set; }
    [StringLength(50)] public string? TipoJuego { get; set; }
    public bool? ControlEsfinteres { get; set; }
    public string? Miedos { get; set; }
    public string? Observaciones { get; set; }
}

public sealed class DosisVacunaRegistroDto
{
    [Range(1, int.MaxValue)] public int IdVacuna { get; set; }
    [Range(1, 100)] public int NumeroDosis { get; set; }
    public bool Aplicada { get; set; }
    public DateOnly? FechaAplicacion { get; set; }
    [StringLength(300)] public string? Observacion { get; set; }
}

public sealed class DocumentoRegistroDto
{
    [Range(1, int.MaxValue)] public int IdTipoDocumento { get; set; }
    public bool Entregado { get; set; }
    public DateOnly? FechaEntrega { get; set; }
    [StringLength(300)] public string? Observacion { get; set; }
}

public sealed class CasaRegistroDto
{
    [Required, StringLength(20)] public string TipoCasa { get; set; } = string.Empty;
    [Required, StringLength(20)] public string TituloPropiedad { get; set; } = string.Empty;
    [Required, StringLength(20)] public string EstadoCasa { get; set; } = string.Empty;
}

public sealed class RegistroIntegralMatriculaResponse
{
    public int IdNino { get; init; }
    public int IdMatricula { get; init; }
    public string EstadoMatricula { get; init; } = MatriculaEstado.Vigente;
    public int? IdMatriculaCerrada { get; init; }
    public IReadOnlyDictionary<string, int> Personas { get; init; } = new Dictionary<string, int>();
}

public static class MatriculaEstado
{
    public const string PorClasificar = "POR_CLASIFICAR";
    public const string Vigente = "VIGENTE";
    public const string Cerrada = "CERRADA";
    public const string Anulada = "ANULADA";
}
