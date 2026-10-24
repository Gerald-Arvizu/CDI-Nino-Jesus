namespace API_CDI_NINO_JESUS.Models
{
    public class EmpleadoRequest
    {
        public int? IdSolicitud { get; set; }

        public int IdCargo { get; set; }

        public string Nombres { get; set; } = null!;

        public string Apellidos { get; set; } = null!;

        public string Cedula { get; set; } = null!;

        public DateOnly FechaNacimiento { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? Direccion { get; set; }

        public DateOnly FechaIngreso { get; set; }

        public string? Estado { get; set; }

        public string? Observaciones { get; set; }
    }
}