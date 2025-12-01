namespace SistemaMatriculas.Models;

/// <summary>
/// Representa una matrícula académica en el sistema.
/// Contiene toda la información relacionada con el proceso de matrícula de un estudiante,
/// incluyendo datos del estudiante, programa académico y período.
/// </summary>
public class Matricula
{
    /// <summary>
    /// Número único de identificación de la matrícula.
    /// Formato: MAT-YYYYMMDD-####
    /// </summary>
    public string NumeroMatricula { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora en que se realizó la matrícula.
    /// </summary>
    public DateTime FechaMatricula { get; set; }

    /// <summary>
    /// Información personal del estudiante matriculado.
    /// </summary>
    public Estudiante Estudiante { get; set; } = new();

    /// <summary>
    /// Información del programa académico al que se matricula el estudiante.
    /// </summary>
    public Programa Programa { get; set; } = new();

    /// <summary>
    /// Período académico para el cual se realiza la matrícula.
    /// Formato típico: YYYY-# (ej: 2025-1)
    /// </summary>
    public string PeriodoAcademico { get; set; } = string.Empty;

    /// <summary>
    /// Estado actual de la matrícula (Activa, Cancelada, etc.).
    /// Valor por defecto: "Activa"
    /// </summary>
    public string Estado { get; set; } = "Activa";
}

/// <summary>
/// Representa la información personal de un estudiante.
/// Contiene todos los datos de identificación y contacto del estudiante.
/// </summary>
public class Estudiante
{
    /// <summary>
    /// Número de documento de identidad del estudiante.
    /// </summary>
    public string DocumentoIdentidad { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de documento de identidad (CC, TI, CE, PAS, etc.).
    /// </summary>
    public string TipoDocumento { get; set; } = string.Empty;

    /// <summary>
    /// Nombres del estudiante.
    /// </summary>
    public string Nombres { get; set; } = string.Empty;

    /// <summary>
    /// Apellidos del estudiante.
    /// </summary>
    public string Apellidos { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de nacimiento del estudiante.
    /// </summary>
    public DateTime FechaNacimiento { get; set; }

    /// <summary>
    /// Dirección de correo electrónico del estudiante.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Número de teléfono de contacto del estudiante.
    /// </summary>
    public string Telefono { get; set; } = string.Empty;

    /// <summary>
    /// Dirección física de residencia del estudiante.
    /// </summary>
    public string Direccion { get; set; } = string.Empty;
}

/// <summary>
/// Representa un programa académico del sistema educativo.
/// Contiene toda la información relacionada con un programa de formación.
/// </summary>
public class Programa
{
    /// <summary>
    /// Código único que identifica al programa académico.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre completo del programa académico.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Nivel académico del programa (Técnico, Tecnólogo, Profesional, etc.).
    /// </summary>
    public string Nivel { get; set; } = string.Empty;

    /// <summary>
    /// Duración del programa expresada en meses.
    /// </summary>
    public int DuracionMeses { get; set; }

    /// <summary>
    /// Modalidad de estudio del programa (Presencial, Virtual, Mixta, etc.).
    /// </summary>
    public string Modalidad { get; set; } = string.Empty;
}

