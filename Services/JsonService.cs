using Newtonsoft.Json;
using SistemaMatriculas.Models;

namespace SistemaMatriculas.Services;

public class JsonService
{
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

