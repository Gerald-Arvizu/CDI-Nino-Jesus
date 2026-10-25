using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models
{
    public class NuevaSolicitudViewModel
    {
        [Required]
        public DateOnly FechaSolicitud { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres y apellidos.")]
        [StringLength(150)]
        public string NombresApellidos { get; set; } = "";

        [StringLength(150)]
        public string? LugarNacimiento { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        [StringLength(300)]
        public string? Direccion { get; set; }

        // ==========================================
        // DATOS DE CONTACTO
        // ==========================================
        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        public string? Correo { get; set; }

        [StringLength(50)]
        public string? EstadoCivil { get; set; }

        [StringLength(150)]
        public string? ProfesionOficio { get; set; }

        [StringLength(150)]
        public string? NombreConyuge { get; set; }

        [StringLength(150)]
        public string? OcupacionConyuge { get; set; }

        [StringLength(200)]
        public string? LugarTrabajoConyuge { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cargo.")]
        public int IdCargo { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoSolicitud { get; set; } = "Pendiente";

        [StringLength(500)]
        public string? Observaciones { get; set; }

        public List<CargoViewModel> Cargos { get; set; }
            = new List<CargoViewModel>();
    }
}
