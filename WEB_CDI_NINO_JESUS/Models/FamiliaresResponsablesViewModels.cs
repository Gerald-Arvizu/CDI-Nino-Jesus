using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_CDI_NINO_JESUS.Models;

public sealed class FamiliarViewModel
{
    public int IdFamiliar { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el apellido.")]
    [StringLength(100)]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = string.Empty;

    [Display(Name = "Edad")]
    public int? Edad { get; set; }

    [StringLength(20)]
    [Display(Name = "Cédula")]
    public string? Cedula { get; set; }

    [StringLength(100)]
    [Display(Name = "Escolaridad")]
    public string? Escolaridad { get; set; }

    [StringLength(100)]
    [Display(Name = "Ocupación")]
    public string? Ocupacion { get; set; }

    [StringLength(100)]
    [Display(Name = "Lugar de trabajo")]
    public string? LugarTrabajo { get; set; }

    public int? IdNino { get; set; }
}

public sealed class NinoFamiliarRelacionViewModel
{
    public int IdNino { get; set; }
    public int IdFamiliar { get; set; }
    public string Parentesco { get; set; } = string.Empty;
    public FamiliarViewModel Familiar { get; set; } = new();
}

public sealed class FamiliarRelacionResumenViewModel
{
    public int IdNino { get; set; }
    public string NombreNino { get; set; } = string.Empty;
    public string Parentesco { get; set; } = string.Empty;
}

public sealed class ResponsableRelacionResumenViewModel
{
    public int IdNino { get; set; }
    public int IdMatricula { get; set; }
    public string NombreNino { get; set; } = string.Empty;
    public string Parentesco { get; set; } = string.Empty;
    public string? EstadoMatricula { get; set; }
}

public sealed class FamiliarAsignacionViewModel
{
    [Range(1, int.MaxValue)]
    public int IdNino { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un familiar.")]
    [Display(Name = "Familiar")]
    public int IdFamiliar { get; set; }

    [Required(ErrorMessage = "Ingrese el parentesco.")]
    [StringLength(50)]
    [Display(Name = "Parentesco")]
    public string Parentesco { get; set; } = string.Empty;

    public List<SelectListItem> Familiares { get; set; } = [];
}

public sealed class ResponsableViewModel
{
    public int IdResponsable { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el apellido.")]
    [StringLength(100)]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = string.Empty;

    public int? Edad { get; set; }

    [StringLength(20)]
    [Display(Name = "Cédula")]
    public string? Cedula { get; set; }

    [StringLength(100)]
    [Display(Name = "Ocupación")]
    public string? Ocupacion { get; set; }

    [StringLength(100)]
    [Display(Name = "Escolaridad")]
    public string? Escolaridad { get; set; }

    [Required(ErrorMessage = "Ingrese la dirección actual.")]
    [Display(Name = "Dirección actual")]
    public string DireccionActual { get; set; } = string.Empty;

    [RegularExpression("^[0-9]{8}$", ErrorMessage = "Ingrese 8 dígitos.")]
    [Display(Name = "Teléfono de casa")]
    public string? TelefonoCasa { get; set; }

    [RegularExpression("^[0-9]{8}$", ErrorMessage = "Ingrese 8 dígitos.")]
    [Display(Name = "Celular")]
    public string? Celular { get; set; }

    [StringLength(100)]
    [Display(Name = "Lugar de trabajo")]
    public string? LugarTrabajo { get; set; }

    [RegularExpression("^[0-9]{8}$", ErrorMessage = "Ingrese 8 dígitos.")]
    [Display(Name = "Teléfono del trabajo")]
    public string? TelefonoTrabajo { get; set; }

    [StringLength(100)]
    [Display(Name = "Horario de trabajo")]
    public string? HorarioTrabajo { get; set; }

    [Display(Name = "Salario")]
    public decimal? Salario { get; set; }

    [StringLength(50)]
    [Display(Name = "Estado civil")]
    public string? EstadoCivil { get; set; }

    public int? IdNino { get; set; }
}

public sealed class MatriculaViewModel
{
    public int IdMatricula { get; set; }
    public string? Estado { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string? MotivoCierre { get; set; }

    [Required(ErrorMessage = "Seleccione la fecha de matrícula.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de matrícula")]
    public DateOnly? FechaMatricula { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un niño.")]
    [Display(Name = "Niño")]
    public int IdNino { get; set; }

    [StringLength(50)]
    [Display(Name = "Área CDI")]
    public string? AreaCdi { get; set; }

    [StringLength(50)]
    [Display(Name = "Nivel")]
    public string? Nivel { get; set; }

    [Display(Name = "Cuota mensual")]
    public decimal? CuotaMensual { get; set; }

    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public string? NombreNino { get; set; }
    public List<SelectListItem> Ninos { get; set; } = [];
}

public sealed class MatriculaDetalleViewModel
{
    public MatriculaViewModel Matricula { get; set; } = new();
    public List<MatriculaResponsableViewModel> Responsables { get; set; } = [];
    public string? ErrorResponsables { get; set; }
    public List<DocumentoViewModel> Documentos { get; set; } = [];
    public string? ErrorDocumentos { get; set; }
    public List<CasaViewModel> Casas { get; set; } = [];
    public string? ErrorCasas { get; set; }
}

public sealed class MatriculaResponsableViewModel
{
    public int IdMatricula { get; set; }
    public int IdResponsable { get; set; }
    public string Parentesco { get; set; } = string.Empty;
    public ResponsableViewModel Responsable { get; set; } = new();
}

public sealed class ResponsableAsignacionViewModel
{
    [Range(1, int.MaxValue)]
    public int IdNino { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione la matrícula.")]
    [Display(Name = "Matrícula")]
    public int IdMatricula { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione el responsable.")]
    [Display(Name = "Responsable")]
    public int IdResponsable { get; set; }

    [Required(ErrorMessage = "Ingrese el parentesco.")]
    [StringLength(20)]
    [Display(Name = "Parentesco")]
    public string Parentesco { get; set; } = string.Empty;

    public List<SelectListItem> Matriculas { get; set; } = [];
    public List<SelectListItem> Responsables { get; set; } = [];
}

public sealed class ContactoEmergenciaViewModel
{
    public int IdContacto { get; set; }

    [Range(1, int.MaxValue)]
    public int IdMatricula { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre del contacto.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string NombreContacto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el apellido del contacto.")]
    [StringLength(100)]
    [Display(Name = "Apellido")]
    public string ApellidoContacto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el parentesco.")]
    [StringLength(50)]
    [Display(Name = "Parentesco")]
    public string Parentesco { get; set; } = string.Empty;

    [RegularExpression("^[0-9]{8}$", ErrorMessage = "Ingrese un celular de 8 dígitos.")]
    [Display(Name = "Celular")]
    public string? Celular { get; set; }

    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Display(Name = "Contacto principal")]
    public bool EsContactoPrincipal { get; set; }

    public int IdNino { get; set; }
    public string? MatriculaDescripcion { get; set; }
    public List<SelectListItem> Matriculas { get; set; } = [];
}

public sealed class NinoDetalleViewModel
{
    public NinoViewModel Nino { get; set; } = new();
    public SaludViewModel? Salud { get; set; }
    public HabitoViewModel? Habito { get; set; }
    public List<NinoVacunaViewModel> Vacunas { get; set; } = [];
    public List<NinoFamiliarRelacionViewModel> Familiares { get; set; } = [];
    public List<MatriculaResponsableViewModel> Responsables { get; set; } = [];
    public List<ContactoEmergenciaViewModel> ContactosEmergencia { get; set; } = [];
    public List<RetiroPersonalViewModel> PersonasAutorizadas { get; set; } = [];
    public List<DocumentoViewModel> Documentos { get; set; } = [];
    public List<MatriculaViewModel> Matriculas { get; set; } = [];
    public string? ErrorFamiliares { get; set; }
    public string? ErrorSalud { get; set; }
    public string? ErrorHabitos { get; set; }
    public string? ErrorVacunas { get; set; }
    public string? ErrorMatriculas { get; set; }
    public string? ErrorResponsables { get; set; }
    public string? ErrorContactos { get; set; }
    public string? ErrorPersonasAutorizadas { get; set; }
    public string? ErrorDocumentos { get; set; }
}
