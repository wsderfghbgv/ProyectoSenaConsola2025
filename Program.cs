using SistemaMatriculas.Models;
using SistemaMatriculas.Services;

namespace SistemaMatriculas;

class Program
{
    static void Main(string[] args)
    {
        var formularioService = new FormularioService();
        var jsonService = new JsonService();
        var pdfService = new PdfService();

        bool continuar = true;

        while (continuar)
        {
            try
            {
                // Capturar datos del formulario
                Matricula matricula = formularioService.CapturarDatosMatricula();

                // Mostrar resumen
                formularioService.MostrarResumen(matricula);

                // Confirmar
                Console.Write("\n¿Desea guardar esta matrícula? (S/N): ");
                string? confirmacion = Console.ReadLine()?.ToUpper();

                if (confirmacion == "S" || confirmacion == "SI")
                {
                    // Crear directorio de salida si no existe
                    string directorioSalida = Path.Combine(Directory.GetCurrentDirectory(), "Matriculas");
                    if (!Directory.Exists(directorioSalida))
                    {
                        Directory.CreateDirectory(directorioSalida);
                    }

                    // Generar nombres de archivo
                    string nombreArchivo = $"Matricula_{matricula.NumeroMatricula.Replace("-", "_")}";
                    string rutaJson = Path.Combine(directorioSalida, $"{nombreArchivo}.json");
                    string rutaPdf = Path.Combine(directorioSalida, $"{nombreArchivo}.pdf");

                    // Generar JSON
                    Console.WriteLine("\nGenerando archivo JSON...");
                    jsonService.GuardarMatricula(matricula, rutaJson);

                    // Generar PDF
                    Console.WriteLine("Generando archivo PDF...");
                    pdfService.GenerarPdf(matricula, rutaPdf);

                    Console.WriteLine("\n✓ Matrícula procesada exitosamente!");
                    Console.WriteLine($"  Archivos guardados en: {directorioSalida}");
                }
                else
                {
                    Console.WriteLine("\nMatrícula cancelada.");
                }

                // Preguntar si desea continuar
                Console.Write("\n¿Desea registrar otra matrícula? (S/N): ");
                string? respuesta = Console.ReadLine()?.ToUpper();
                continuar = (respuesta == "S" || respuesta == "SI");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error: {ex.Message}");
                Console.Write("\n¿Desea intentar de nuevo? (S/N): ");
                string? respuesta = Console.ReadLine()?.ToUpper();
                continuar = (respuesta == "S" || respuesta == "SI");
            }
        }

        Console.WriteLine("\n¡Gracias por usar el Sistema de Matrículas!");
        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}

