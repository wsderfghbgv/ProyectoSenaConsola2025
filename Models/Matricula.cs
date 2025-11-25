namespace SistemaMatriculas.Models;

public class Matricula
{
    public string NumeroMatricula { get; set; } = string.Empty;
    public DateTime FechaMatricula { get; set; }
    public Estudiante Estudiante { get; set; } = new();
    public Programa Programa { get; set; } = new();
    public string PeriodoAcademico { get; set; } = string.Empty;
    public string Estado { get; set; } = "Activa";
}

public class Estudiante
{
    public string DocumentoIdentidad { get; set; } = string.Empty;
    public string TipoDocumento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}

public class Programa
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public int DuracionMeses { get; set; }
    public string Modalidad { get; set; } = string.Empty;
}

