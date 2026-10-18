namespace API_CDI_NINO_JESUS.DTOs;

public class MatriculaResponsableDto
{
    public int IdMatricula { get; set; }

    public int IdResponsable { get; set; }

    public string Parentesco { get; set; } = null!;
}