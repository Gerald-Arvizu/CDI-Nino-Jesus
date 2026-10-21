namespace WEB_CDI_NINO_JESUS.Models
{
    public class CargoViewModel
    {
        public int IdCargo { get; set; }

        public string NombreCargo { get; set; } = "";

        public string? Descripcion { get; set; }

        public bool Activo { get; set; }
    }
}