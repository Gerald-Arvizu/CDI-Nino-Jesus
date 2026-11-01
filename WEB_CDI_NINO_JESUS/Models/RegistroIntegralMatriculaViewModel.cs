using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class RegistroIntegralMatriculaViewModel
{
    public int? IdNino { get; set; }
    [Required] public DateOnly FechaMatricula { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(50)] public string? AreaCdi { get; set; }
    [StringLength(50)] public string? Nivel { get; set; }
    [Range(0, 999999999)] public decimal? CuotaMensual { get; set; }
    public string? Observaciones { get; set; }
    public bool RegistrarNino { get; set; }
    public NinoViewModel NuevoNino { get; set; } = new();
    public int? IdMatriculaVigenteACerrar { get; set; }
    public bool ConfirmarCierreMatriculaVigente { get; set; }
    public DateOnly? FechaFinMatriculaAnterior { get; set; }
    public List<MatriculaLegadaResolutionViewModel> MatriculasLegadas { get; set; } = [];
    public List<PersonaVinculoWizardViewModel> Personas { get; set; } = [new()];
    public bool IncluirSalud { get; set; }
    public SaludWizardViewModel Salud { get; set; } = new();
    public bool IncluirHabitos { get; set; }
    public HabitosWizardViewModel Habitos { get; set; } = new();
    public List<DosisVacunaWizardViewModel> DosisVacunas { get; set; } = [];
    public List<DocumentoWizardViewModel> Documentos { get; set; } = [];
    public bool IncluirCasa { get; set; }
    public string? TipoCasa { get; set; }
    public string? TituloPropiedad { get; set; }
    public string? EstadoCasa { get; set; }
}

public sealed class PersonaVinculoWizardViewModel
{
    public int? IdPersonaExistente { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public bool EsResponsable { get; set; }
    public bool EsFamiliar { get; set; }
    public bool EsContactoEmergencia { get; set; }
    public bool EsAutorizadaRetiro { get; set; }
    public string? ParentescoResponsable { get; set; }
    public string? ParentescoFamiliar { get; set; }
    public string? ParentescoEmergencia { get; set; }
    public string? ParentescoRetiro { get; set; }
    public bool EsPrincipal { get; set; }
    public string? HorarioRetiro { get; set; }
    public string? ObservacionesRetiro { get; set; }
    public int? Edad { get; set; }
    public string? Ocupacion { get; set; }
    public string? Escolaridad { get; set; }
    public string? LugarTrabajo { get; set; }
    public string? TelefonoTrabajo { get; set; }
    public string? HorarioTrabajo { get; set; }
    public decimal? Salario { get; set; }
    public string? EstadoCivil { get; set; }
}

public sealed class SaludWizardViewModel
{
    public string? NacimientoTermino { get; set; }
    public string? TipoParto { get; set; }
    public bool? LloroAlNacer { get; set; }
    public string? Enfermedades { get; set; }
    public bool? Alergias { get; set; }
    public string? TipoAlergia { get; set; }
    public bool? Discapacidad { get; set; }
    public string? TipoDiscapacidad { get; set; }
    public string? CuidadosEnfermedad { get; set; }
    public string? Observaciones { get; set; }
}

public sealed class HabitosWizardViewModel
{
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
}

public sealed class DosisVacunaWizardViewModel
{
    public int? IdVacuna { get; set; }
    [Range(1, 100)] public int NumeroDosis { get; set; } = 1;
    public bool Aplicada { get; set; }
    public DateOnly? FechaAplicacion { get; set; }
    public string? Observacion { get; set; }
}

public sealed class DocumentoWizardViewModel
{
    public int? IdTipoDocumento { get; set; }
    public bool Entregado { get; set; }
    public DateOnly? FechaEntrega { get; set; }
    public string? Observacion { get; set; }
}

public sealed class MatriculaLegadaResolutionViewModel
{
    public int IdMatricula { get; set; }
    public string EstadoFinal { get; set; } = "CERRADA";
    public DateOnly? FechaFin { get; set; }
    public bool Confirmar { get; set; }
    public string? Motivo { get; set; }
}

public sealed class RegistroIntegralMatriculaResponseViewModel
{
    public int IdNino { get; set; }
    public int IdMatricula { get; set; }
}

public sealed class PersonaOpcionViewModel
{
    public int IdPersona { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? DocumentoEnmascarado { get; set; }
}
