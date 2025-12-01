using SistemaMatriculas.Models;

namespace SistemaMatriculas.Services;

/// <summary>
/// Servicio encargado de la captura y validación de datos de matrícula mediante formularios interactivos.
/// Proporciona funcionalidades para mostrar formularios, capturar datos del usuario,
/// generar números de matrícula y mostrar resúmenes.
/// </summary>
public class FormularioService
{
    /// <summary>
    /// Captura los datos de una matrícula mediante un formulario interactivo en consola.
    /// Solicita al usuario información del estudiante, programa académico y período.
    /// Genera automáticamente un número de matrícula único y la fecha de matrícula.
    /// </summary>
    /// <returns>
    /// Un objeto <see cref="Matricula"/> con todos los datos capturados del formulario.
    /// </returns>
    public Matricula CapturarDatosMatricula()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine("        SISTEMA DE MATRÍCULAS - FORMULARIO");
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine();

        var matricula = new Matricula
        {
            NumeroMatricula = GenerarNumeroMatricula(),
            FechaMatricula = DateTime.Now
        };

        Console.WriteLine($"Número de Matrícula: {matricula.NumeroMatricula}");
        Console.WriteLine($"Fecha de Matrícula: {matricula.FechaMatricula:dd/MM/yyyy}");
        Console.WriteLine();

        // Datos del Estudiante
        Console.WriteLine("─── DATOS DEL ESTUDIANTE ───");
        Console.Write("Tipo de Documento (CC, TI, CE, etc.): ");
        matricula.Estudiante.TipoDocumento = Console.ReadLine() ?? "";

        Console.Write("Número de Documento: ");
        matricula.Estudiante.DocumentoIdentidad = Console.ReadLine() ?? "";

        Console.Write("Nombres: ");
        matricula.Estudiante.Nombres = Console.ReadLine() ?? "";

        Console.Write("Apellidos: ");
        matricula.Estudiante.Apellidos = Console.ReadLine() ?? "";

        Console.Write("Fecha de Nacimiento (dd/MM/yyyy): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime fechaNac))
        {
            matricula.Estudiante.FechaNacimiento = fechaNac;
        }

        Console.Write("Email: ");
        matricula.Estudiante.Email = Console.ReadLine() ?? "";

        Console.Write("Teléfono: ");
        matricula.Estudiante.Telefono = Console.ReadLine() ?? "";

        Console.Write("Dirección: ");
        matricula.Estudiante.Direccion = Console.ReadLine() ?? "";

        Console.WriteLine();

        // Datos del Programa
        Console.WriteLine("─── DATOS DEL PROGRAMA ACADÉMICO ───");
        Console.Write("Código del Programa: ");
        matricula.Programa.Codigo = Console.ReadLine() ?? "";

        Console.Write("Nombre del Programa: ");
        matricula.Programa.Nombre = Console.ReadLine() ?? "";

        Console.Write("Nivel (Técnico, Tecnólogo, etc.): ");
        matricula.Programa.Nivel = Console.ReadLine() ?? "";

        Console.Write("Duración en Meses: ");
        if (int.TryParse(Console.ReadLine(), out int duracion))
        {
            matricula.Programa.DuracionMeses = duracion;
        }

        Console.Write("Modalidad (Presencial, Virtual, Mixta): ");
        matricula.Programa.Modalidad = Console.ReadLine() ?? "";

        Console.WriteLine();

        // Período Académico
        Console.Write("Período Académico (ej: 2025-1): ");
        matricula.PeriodoAcademico = Console.ReadLine() ?? "";

        Console.WriteLine();
        Console.WriteLine("═══════════════════════════════════════════════════");

        return matricula;
    }

    /// <summary>
    /// Genera un número de matrícula único basado en la fecha actual y un número aleatorio.
    /// El formato generado es: MAT-YYYYMMDD-####
    /// </summary>
    /// <returns>
    /// Una cadena con el número de matrícula generado en formato MAT-YYYYMMDD-####
    /// </returns>
    private string GenerarNumeroMatricula()
    {
        // Genera un número de matrícula único basado en fecha y número aleatorio
        var fecha = DateTime.Now;
        var random = new Random();
        return $"MAT-{fecha:yyyyMMdd}-{random.Next(1000, 9999)}";
    }

    /// <summary>
    /// Muestra un resumen visual de los datos de la matrícula capturada.
    /// Presenta la información más relevante de forma clara y organizada.
    /// </summary>
    /// <param name="matricula">
    /// Objeto <see cref="Matricula"/> del cual se mostrará el resumen.
    /// </param>
    public void MostrarResumen(Matricula matricula)
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine("              RESUMEN DE MATRÍCULA");
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine($"Número de Matrícula: {matricula.NumeroMatricula}");
        Console.WriteLine($"Fecha: {matricula.FechaMatricula:dd/MM/yyyy}");
        Console.WriteLine($"Estudiante: {matricula.Estudiante.Nombres} {matricula.Estudiante.Apellidos}");
        Console.WriteLine($"Documento: {matricula.Estudiante.TipoDocumento} {matricula.Estudiante.DocumentoIdentidad}");
        Console.WriteLine($"Programa: {matricula.Programa.Nombre}");
        Console.WriteLine($"Período: {matricula.PeriodoAcademico}");
        Console.WriteLine();
        Console.WriteLine("═══════════════════════════════════════════════════");
    }
}

