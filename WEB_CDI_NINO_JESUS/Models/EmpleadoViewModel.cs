namespace WEB_CDI_NINO_JESUS.Models
{
    public class EmpleadoViewModel
    {
        public int IdEmpleado { get; set; }

        public int? IdSolicitud { get; set; }

        public int IdCargo { get; set; }

        // ==========================================
        // NOMBRE DEL CARGO
        // ==========================================
        public string? NombreCargo { get; set; }

        public string? Nombres { get; set; }

        public string? Apellidos { get; set; }

        public string? Cedula { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string? Direccion { get; set; }

        public DateOnly? FechaIngreso { get; set; }

        public string? Estado { get; set; }

        public string? Observaciones { get; set; }
    }
}