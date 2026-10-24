namespace API_CDI_NINO_JESUS.Models
{
    public class SolicitudEmpleoRequest
    {
        public DateOnly FechaSolicitud { get; set; }

        public string NombresApellidos { get; set; } = null!;

        public string? LugarNacimiento { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        public string? Direccion { get; set; }

        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? EstadoCivil { get; set; }

        public string? ProfesionOficio { get; set; }

        public string? NombreConyuge { get; set; }

        public string? OcupacionConyuge { get; set; }

        public string? LugarTrabajoConyuge { get; set; }

        public int IdCargo { get; set; }

        public string EstadoSolicitud { get; set; } = "Pendiente";

        public string? Observaciones { get; set; }
    }
}