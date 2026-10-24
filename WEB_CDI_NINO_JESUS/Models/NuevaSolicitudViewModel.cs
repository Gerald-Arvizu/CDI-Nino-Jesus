using System.ComponentModel.DataAnnotations;

namespace WEB_CDI_NINO_JESUS.Models
{
    public class NuevaSolicitudViewModel
    {
        [Required]
        public DateOnly FechaSolicitud { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres y apellidos.")]
        public string NombresApellidos { get; set; } = "";

        public string? LugarNacimiento { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        public string? Direccion { get; set; }

        // ==========================================
        // DATOS DE CONTACTO
        // ==========================================
        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? EstadoCivil { get; set; }

        public string? ProfesionOficio { get; set; }

        public string? NombreConyuge { get; set; }

        public string? OcupacionConyuge { get; set; }

        public string? LugarTrabajoConyuge { get; set; }

        [Required(ErrorMessage = "Seleccione un cargo.")]
        public int IdCargo { get; set; }

        public string EstadoSolicitud { get; set; } = "Pendiente";

        public string? Observaciones { get; set; }

        public List<CargoViewModel> Cargos { get; set; }
            = new List<CargoViewModel>();
    }
}