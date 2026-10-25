namespace WEB_CDI_NINO_JESUS.Models
{
    public class SolicitudEmpleoViewModel
    {
        public int IdSolicitud { get; set; }

        public DateOnly FechaSolicitud { get; set; }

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

        public int IdCargo { get; set; }

        public CargoViewModel? IdCargoNavigation { get; set; }

        public string EstadoSolicitud { get; set; } = "";

        public string? Observaciones { get; set; }
    }
}
