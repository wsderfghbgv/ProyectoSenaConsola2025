using Newtonsoft.Json;
using SistemaMatriculas.Models;

namespace SistemaMatriculas.Services;

/// <summary>
/// Servicio encargado de la serialización y almacenamiento de matrículas en formato JSON.
/// Utiliza la biblioteca Newtonsoft.Json para convertir objetos Matricula a formato JSON
/// y guardarlos en archivos del sistema.
/// </summary>
public class JsonService
{
    /// <summary>
    /// Serializa un objeto Matricula a formato JSON y lo guarda en un archivo.
    /// El JSON se formatea con indentación para mejorar la legibilidad.
    /// </summary>
    /// <param name="matricula">
    /// Objeto <see cref="Matricula"/> que se serializará a JSON.
    /// </param>
    /// <param name="rutaArchivo">
    /// Ruta completa del archivo donde se guardará el JSON generado.
    /// </param>
    /// <exception cref="Exception">
    /// Se lanza cuando ocurre un error durante la serialización o escritura del archivo.
    /// </exception>
    public void GuardarMatricula(Matricula matricula, string rutaArchivo)
    {
        try
        {
            var json = JsonConvert.SerializeObject(matricula, Formatting.Indented);
            File.WriteAllText(rutaArchivo, json);
            Console.WriteLine($"✓ JSON guardado exitosamente en: {rutaArchivo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error al guardar JSON: {ex.Message}");
            throw;
        }
    }
}

