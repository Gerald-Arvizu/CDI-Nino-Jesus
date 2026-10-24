namespace WEB_CDI_NINO_JESUS.Models
{
    public class NuevaEmpleadoViewModel
    {
        // ==========================================
        // SOLICITUD DE EMPLEO
        // ==========================================
        public int? IdSolicitud { get; set; }


        // ==========================================
        // CARGO
        // ==========================================
        public int IdCargo { get; set; }


        // ==========================================
        // DATOS PERSONALES
        // ==========================================
        public string? Nombres { get; set; }

        public string? Apellidos { get; set; }

        public string? Cedula { get; set; }

        public DateOnly? FechaNacimiento { get; set; }


        // ==========================================
        // DATOS DE CONTACTO
        // ==========================================
        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? Direccion { get; set; }


        // ==========================================
        // DATOS LABORALES
        // ==========================================
        public DateOnly? FechaIngreso { get; set; }

        public string? Estado { get; set; }

        public string? Observaciones { get; set; }


        // ==========================================
        // LISTA DE CARGOS
        // ==========================================
        public List<CargoViewModel> Cargos { get; set; }
            = new List<CargoViewModel>();


        // ==========================================
        // LISTA DE SOLICITUDES DE EMPLEO
        // ==========================================
        public List<SolicitudEmpleoViewModel> Solicitudes { get; set; }
            = new List<SolicitudEmpleoViewModel>();
    }
}