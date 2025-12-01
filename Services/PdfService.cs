using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaMatriculas.Models;

namespace SistemaMatriculas.Services;

/// <summary>
/// Servicio encargado de la generación de documentos PDF profesionales para matrículas.
/// Utiliza la biblioteca QuestPDF para crear documentos PDF con formato estructurado,
/// incluyendo información de la matrícula, datos del estudiante y programa académico.
/// </summary>
public class PdfService
{
    /// <summary>
    /// Genera un documento PDF profesional con toda la información de una matrícula.
    /// El PDF incluye:
    /// - Información de la matrícula (número, fecha, estado, período)
    /// - Datos completos del estudiante
    /// - Información del programa académico
    /// - Encabezado y pie de página con formato profesional
    /// </summary>
    /// <param name="matricula">
    /// Objeto <see cref="Matricula"/> del cual se generará el documento PDF.
    /// </param>
    /// <param name="rutaArchivo">
    /// Ruta completa del archivo donde se guardará el PDF generado.
    /// </param>
    /// <exception cref="Exception">
    /// Se lanza cuando ocurre un error durante la generación o guardado del PDF.
    /// </exception>
    public void GenerarPdf(Matricula matricula, string rutaArchivo)
    {
        try
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .AlignCenter()
                        .Text("SISTEMA DE MATRÍCULAS")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            // Información de la Matrícula
                            column.Item().Background(Colors.Grey.Lighten3)
                                .Padding(10)
                                .Column(col =>
                                {
                                    col.Item().Text("INFORMACIÓN DE MATRÍCULA").Bold().FontSize(14);
                                    col.Item().Text($"Número de Matrícula: {matricula.NumeroMatricula}");
                                    col.Item().Text($"Fecha de Matrícula: {matricula.FechaMatricula:dd/MM/yyyy}");
                                    col.Item().Text($"Estado: {matricula.Estado}");
                                    col.Item().Text($"Período Académico: {matricula.PeriodoAcademico}");
                                });

                            // Información del Estudiante
                            column.Item().Background(Colors.Blue.Lighten5)
                                .Padding(10)
                                .Column(col =>
                                {
                                    col.Item().Text("DATOS DEL ESTUDIANTE").Bold().FontSize(14);
                                    col.Item().Text($"Tipo de Documento: {matricula.Estudiante.TipoDocumento}");
                                    col.Item().Text($"Número de Documento: {matricula.Estudiante.DocumentoIdentidad}");
                                    col.Item().Text($"Nombres: {matricula.Estudiante.Nombres}");
                                    col.Item().Text($"Apellidos: {matricula.Estudiante.Apellidos}");
                                    col.Item().Text($"Fecha de Nacimiento: {matricula.Estudiante.FechaNacimiento:dd/MM/yyyy}");
                                    col.Item().Text($"Email: {matricula.Estudiante.Email}");
                                    col.Item().Text($"Teléfono: {matricula.Estudiante.Telefono}");
                                    col.Item().Text($"Dirección: {matricula.Estudiante.Direccion}");
                                });

                            // Información del Programa
                            column.Item().Background(Colors.Green.Lighten5)
                                .Padding(10)
                                .Column(col =>
                                {
                                    col.Item().Text("PROGRAMA ACADÉMICO").Bold().FontSize(14);
                                    col.Item().Text($"Código: {matricula.Programa.Codigo}");
                                    col.Item().Text($"Nombre: {matricula.Programa.Nombre}");
                                    col.Item().Text($"Nivel: {matricula.Programa.Nivel}");
                                    col.Item().Text($"Duración: {matricula.Programa.DuracionMeses} meses");
                                    col.Item().Text($"Modalidad: {matricula.Programa.Modalidad}");
                                });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(8)
                        .FontColor(Colors.Grey.Medium);
                });
            })
            .GeneratePdf(rutaArchivo);

            Console.WriteLine($"✓ PDF generado exitosamente en: {rutaArchivo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error al generar PDF: {ex.Message}");
            throw;
        }
    }
}

