using System;
using System.Collections.Generic;

namespace API_CDI_NINO_JESUS.Data;

public partial class Nino
{
    public int IdNino { get; set; }

    public string NombreNino { get; set; } = null!;

    public string ApellidoNino { get; set; } = null!;

    public string? NombreConocido { get; set; }

    public string LugarNacimiento { get; set; } = null!;

    public string? DepartamentoNacimiento { get; set; }

    public string? MunicipioNacimiento { get; set; }

    public DateOnly FechaNacimiento { get; set; }

    public string Direccion { get; set; } = null!;

    public bool TieneHermanos { get; set; }

    public int? HermanosMenores7 { get; set; }

    public int? HermanosMayores7 { get; set; }

    public bool Activo { get; set; }

    public virtual Habito? Habito { get; set; }

    public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();

    public virtual ICollection<NinoFamiliar> NinoFamiliars { get; set; } = new List<NinoFamiliar>();

    public virtual ICollection<NinoVacuna> NinoVacunas { get; set; } = new List<NinoVacuna>();

    public virtual Salud? Salud { get; set; }
}
