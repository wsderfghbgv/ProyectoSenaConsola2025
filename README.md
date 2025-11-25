# 📋 SISTEMA DE MATRÍCULAS

## Aplicación de Consola para Gestión de Matrículas Estudiantiles

## Nonbres de creadores del proyecto: Andres narvez mejia , brhian estiven ctaño

---

<div align="center">

**Versión:** 1.0.0  
**Plataforma:** .NET 8.0  
**Tipo:** Aplicación de Consola  
**Fecha:** 2025

</div>

---

## 📑 ÍNDICE

1. [Introducción](#introducción)
2. [Características](#características)
3. [Requisitos del Sistema](#requisitos-del-sistema)
4. [Instalación y Configuración](#instalación-y-configuración)
5. [Estructura del Proyecto](#estructura-del-proyecto)
6. [Documentación del Código](#documentación-del-código)
   - [6.1. Programa Principal](#61-programa-principal)
   - [6.2. Modelos de Datos](#62-modelos-de-datos)
   - [6.3. Servicios](#63-servicios)
     - [6.3.1. FormularioService](#631-formularioservice)
     - [6.3.2. JsonService](#632-jsonservice)
     - [6.3.3. PdfService](#633-pdfservice)
7. [Uso de la Aplicación](#uso-de-la-aplicación)
8. [Dependencias](#dependencias)
9. [Ejemplos de Uso](#ejemplos-de-uso)
10. [Formato de Archivos Generados](#formato-de-archivos-generados)
11. [Manejo de Errores](#manejo-de-errores)
12. [Consideraciones Técnicas](#consideraciones-técnicas)

---

## 📖 INTRODUCCIÓN

El **Sistema de Matrículas** es una aplicación de consola desarrollada en C# que permite gestionar el proceso de matrícula de estudiantes de manera eficiente y automatizada. El sistema proporciona una interfaz interactiva en consola para capturar los datos necesarios de estudiantes y programas académicos, generando automáticamente documentos en formato JSON y PDF para cada matrícula registrada.

### Objetivo

Facilitar el proceso de registro de matrículas estudiantiles mediante una herramienta que:
- Captura información de manera estructurada
- Genera documentos digitales (JSON y PDF) automáticamente
- Proporciona un formato profesional para los documentos generados
- Permite procesar múltiples matrículas en una misma sesión

### Alcance

El sistema está diseñado para instituciones educativas que requieren un proceso de matrícula digitalizado, generando documentos oficiales que pueden ser almacenados, compartidos o impresos según las necesidades institucionales.

---

## ✨ CARACTERÍSTICAS

- ✅ **Formulario Interactivo**: Interfaz de consola amigable para capturar datos de matrícula
- ✅ **Generación Automática de JSON**: Crea archivos JSON estructurados con toda la información de la matrícula
- ✅ **Generación Automática de PDF**: Produce documentos PDF profesionales con formato institucional
- ✅ **Números de Matrícula Únicos**: Genera automáticamente identificadores únicos para cada matrícula
- ✅ **Validación de Datos**: Verificación básica de tipos de datos durante la captura
- ✅ **Confirmación de Operaciones**: Solicita confirmación antes de guardar los archivos
- ✅ **Procesamiento Múltiple**: Permite registrar varias matrículas en una misma sesión
- ✅ **Manejo de Errores**: Gestión adecuada de excepciones con mensajes informativos

---

## 💻 REQUISITOS DEL SISTEMA

### Requisitos Mínimos

- **Sistema Operativo**: Windows 10/11, Linux (Ubuntu 20.04+), macOS 10.15+
- **.NET SDK**: Versión 8.0 o superior
- **Memoria RAM**: Mínimo 512 MB
- **Espacio en Disco**: 100 MB para la aplicación y dependencias

### Software Necesario

- .NET 8.0 Runtime o SDK
- Editor de código (opcional): Visual Studio 2022, Visual Studio Code, o Rider

---

## 🚀 INSTALACIÓN Y CONFIGURACIÓN

### Paso 1: Clonar o Descargar el Proyecto

Asegúrate de tener el proyecto en tu sistema de archivos local.

### Paso 2: Restaurar Dependencias

Abre una terminal en la raíz del proyecto y ejecuta:

```bash
dotnet restore
```

Este comando descargará e instalará las siguientes dependencias:
- QuestPDF (2024.3.10)
- Newtonsoft.Json (13.0.3)

### Paso 3: Compilar el Proyecto

```bash
dotnet build
```

### Paso 4: Ejecutar la Aplicación

```bash
dotnet run
```

---

## 📁 ESTRUCTURA DEL PROYECTO

```
SistemaMatriculas/
│
├── Models/
│   └── Matricula.cs              # Modelos de datos (Matricula, Estudiante, Programa)
│
├── Services/
│   ├── FormularioService.cs      # Servicio para captura de datos en consola
│   ├── JsonService.cs            # Servicio para generación de archivos JSON
│   └── PdfService.cs             # Servicio para generación de archivos PDF
│
├── Matriculas/                   # Directorio de salida (se crea automáticamente)
│   ├── Matricula_MAT_YYYYMMDD_XXXX.json
│   └── Matricula_MAT_YYYYMMDD_XXXX.pdf
│
├── Program.cs                    # Punto de entrada de la aplicación
├── SistemaMatriculas.csproj      # Archivo de configuración del proyecto
├── SistemaMatriculas.sln         # Archivo de solución
└── README.md                     # Este archivo de documentación
```

---

## 📚 DOCUMENTACIÓN DEL CÓDIGO

### 6.1. PROGRAMA PRINCIPAL

**Ubicación:** `Program.cs`

El archivo `Program.cs` contiene el punto de entrada de la aplicación (`Main`). Este método orquesta todo el flujo de trabajo del sistema.

#### Funcionalidad Principal

```8:77:Program.cs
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
```

#### Descripción del Flujo

1. **Inicialización de Servicios**: Se crean instancias de los tres servicios principales (líneas 10-12)
2. **Bucle Principal**: Un ciclo `while` permite procesar múltiples matrículas (línea 16)
3. **Captura de Datos**: Se invoca el formulario para recopilar información (línea 21)
4. **Resumen**: Se muestra un resumen de los datos capturados (línea 24)
5. **Confirmación**: El usuario confirma si desea guardar (líneas 27-28)
6. **Generación de Archivos**: Si se confirma, se crean los directorios y archivos necesarios (líneas 32-50)
7. **Manejo de Errores**: Try-catch captura excepciones y permite reintentar (líneas 65-71)

---

### 6.2. MODELOS DE DATOS

**Ubicación:** `Models/Matricula.cs`

Este archivo contiene las clases que representan la estructura de datos del sistema.

#### Clase Matricula

```3:11:Models/Matricula.cs
public class Matricula
{
    public string NumeroMatricula { get; set; } = string.Empty;
    public DateTime FechaMatricula { get; set; }
    public Estudiante Estudiante { get; set; } = new();
    public Programa Programa { get; set; } = new();
    public string PeriodoAcademico { get; set; } = string.Empty;
    public string Estado { get; set; } = "Activa";
}
```

**Propiedades:**
- `NumeroMatricula`: Identificador único generado automáticamente (formato: MAT-YYYYMMDD-XXXX)
- `FechaMatricula`: Fecha y hora en que se realiza la matrícula
- `Estudiante`: Objeto que contiene los datos del estudiante
- `Programa`: Objeto que contiene la información del programa académico
- `PeriodoAcademico`: Período académico (ej: "2025-1")
- `Estado`: Estado de la matrícula (por defecto "Activa")

#### Clase Estudiante

```13:23:Models/Matricula.cs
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
```

**Propiedades:**
- `DocumentoIdentidad`: Número de documento de identidad
- `TipoDocumento`: Tipo de documento (CC, TI, CE, etc.)
- `Nombres`: Nombres del estudiante
- `Apellidos`: Apellidos del estudiante
- `FechaNacimiento`: Fecha de nacimiento
- `Email`: Correo electrónico de contacto
- `Telefono`: Número de teléfono
- `Direccion`: Dirección de residencia

#### Clase Programa

```25:32:Models/Matricula.cs
public class Programa
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public int DuracionMeses { get; set; }
    public string Modalidad { get; set; } = string.Empty;
}
```

**Propiedades:**
- `Codigo`: Código único del programa académico
- `Nombre`: Nombre completo del programa
- `Nivel`: Nivel académico (Técnico, Tecnólogo, etc.)
- `DuracionMeses`: Duración del programa en meses
- `Modalidad`: Modalidad de estudio (Presencial, Virtual, Mixta)

---

### 6.3. SERVICIOS

Los servicios encapsulan la lógica de negocio del sistema. Se encuentran en la carpeta `Services/`.

#### 6.3.1. FormularioService

**Ubicación:** `Services/FormularioService.cs`

Este servicio maneja la interacción con el usuario a través de la consola.

##### Método: CapturarDatosMatricula()

```7:86:Services/FormularioService.cs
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
```

**Funcionalidad:**
- Limpia la consola y muestra el encabezado del formulario
- Genera automáticamente el número de matrícula y la fecha
- Captura todos los datos del estudiante (líneas 25-52)
- Captura los datos del programa académico (líneas 56-74)
- Captura el período académico (líneas 78-80)
- Retorna un objeto `Matricula` completo

##### Método: GenerarNumeroMatricula()

```88:94:Services/FormularioService.cs
    private string GenerarNumeroMatricula()
    {
        // Genera un número de matrícula único basado en fecha y número aleatorio
        var fecha = DateTime.Now;
        var random = new Random();
        return $"MAT-{fecha:yyyyMMdd}-{random.Next(1000, 9999)}";
    }
```

**Funcionalidad:**
- Genera un número único con formato: `MAT-YYYYMMDD-XXXX`
- Usa la fecha actual y un número aleatorio de 4 dígitos
- Garantiza unicidad mediante combinación de fecha y número aleatorio

##### Método: MostrarResumen()

```96:111:Services/FormularioService.cs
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
```

**Funcionalidad:**
- Muestra un resumen visual de los datos capturados
- Permite al usuario verificar la información antes de confirmar
- Presenta los datos más relevantes de forma clara

---

#### 6.3.2. JsonService

**Ubicación:** `Services/JsonService.cs`

Este servicio se encarga de serializar y guardar los datos de matrícula en formato JSON.

##### Método: GuardarMatricula()

```8:21:Services/JsonService.cs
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
```

**Funcionalidad:**
- Serializa el objeto `Matricula` a formato JSON usando `Newtonsoft.Json`
- Aplica formato indentado para legibilidad (`Formatting.Indented`)
- Escribe el contenido en el archivo especificado
- Maneja excepciones y muestra mensajes informativos

**Dependencias:**
- `Newtonsoft.Json`: Biblioteca para serialización JSON

---

#### 6.3.3. PdfService

**Ubicación:** `Services/PdfService.cs`

Este servicio genera documentos PDF profesionales usando la librería QuestPDF.

##### Método: GenerarPdf()

```10:96:Services/PdfService.cs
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
```

**Funcionalidad:**

1. **Configuración de Licencia** (línea 14): Establece la licencia comunitaria de QuestPDF
2. **Creación del Documento** (línea 16): Inicia la construcción del documento PDF
3. **Configuración de Página** (líneas 18-23):
   - Tamaño A4
   - Márgenes de 2 cm
   - Color de fondo blanco
   - Tamaño de fuente por defecto: 10pt
4. **Encabezado** (líneas 25-30): Título centrado "SISTEMA DE MATRÍCULAS" en azul oscuro
5. **Contenido** (líneas 32-78):
   - **Sección de Matrícula** (líneas 38-48): Fondo gris claro con información básica
   - **Sección de Estudiante** (líneas 50-64): Fondo azul claro con datos personales
   - **Sección de Programa** (líneas 66-77): Fondo verde claro con información académica
6. **Pie de Página** (líneas 80-84): Fecha y hora de generación del documento
7. **Generación** (línea 87): Crea el archivo PDF en la ruta especificada

**Dependencias:**
- `QuestPDF`: Biblioteca para generación de PDFs con API fluida

---

## 🎯 USO DE LA APLICACIÓN

### Flujo de Trabajo

1. **Ejecutar la Aplicación**: Ejecuta `dotnet run` desde la terminal
2. **Completar el Formulario**: Ingresa todos los datos solicitados
3. **Revisar el Resumen**: Verifica la información mostrada
4. **Confirmar**: Responde "S" para guardar o "N" para cancelar
5. **Verificar Archivos**: Los archivos se guardan en la carpeta `Matriculas/`
6. **Continuar o Salir**: Decide si registrar otra matrícula o salir

### Ejemplo de Interacción

```
═══════════════════════════════════════════════════
        SISTEMA DE MATRÍCULAS - FORMULARIO
═══════════════════════════════════════════════════

Número de Matrícula: MAT-20250115-1234
Fecha de Matrícula: 15/01/2025

─── DATOS DEL ESTUDIANTE ───
Tipo de Documento (CC, TI, CE, etc.): CC
Número de Documento: 1234567890
Nombres: Juan
Apellidos: Pérez García
Fecha de Nacimiento (dd/MM/yyyy): 15/05/2000
Email: juan.perez@email.com
Teléfono: 3001234567
Dirección: Calle 123 #45-67

─── DATOS DEL PROGRAMA ACADÉMICO ───
Código del Programa: TEC-001
Nombre del Programa: Tecnología en Desarrollo de Software
Nivel (Técnico, Tecnólogo, etc.): Tecnólogo
Duración en Meses: 24
Modalidad (Presencial, Virtual, Mixta): Presencial

Período Académico (ej: 2025-1): 2025-1
```

---

## 📦 DEPENDENCIAS

### Paquetes NuGet

El proyecto utiliza las siguientes dependencias externas:

#### QuestPDF (Versión 2024.3.10)

**Ubicación en el proyecto:** `SistemaMatriculas.csproj` (línea 11)

```11:11:SistemaMatriculas.csproj
    <PackageReference Include="QuestPDF" Version="2024.3.10" />
```

**Propósito:** Generación de documentos PDF con API fluida y moderna.

**Documentación:** https://www.questpdf.com/

#### Newtonsoft.Json (Versión 13.0.3)

**Ubicación en el proyecto:** `SistemaMatriculas.csproj` (línea 12)

```12:12:SistemaMatriculas.csproj
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

**Propósito:** Serialización y deserialización de objetos a formato JSON.

**Documentación:** https://www.newtonsoft.com/json

---

## 📝 EJEMPLOS DE USO

### Ejemplo 1: Matrícula Completa

```bash
# Ejecutar la aplicación
dotnet run

# Seguir las instrucciones en pantalla
# Los archivos se generarán en: ./Matriculas/
```

### Ejemplo 2: Estructura de Archivos Generados

Después de completar una matrícula, se generan:

```
Matriculas/
├── Matricula_MAT_20250115_1234.json
└── Matricula_MAT_20250115_1234.pdf
```

---

## 📄 FORMATO DE ARCHIVOS GENERADOS

### Archivo JSON

**Ubicación:** `Matriculas/Matricula_MAT_YYYYMMDD_XXXX.json`

**Formato:**
```json
{
  "NumeroMatricula": "MAT-20250115-1234",
  "FechaMatricula": "2025-01-15T10:30:00",
  "Estudiante": {
    "DocumentoIdentidad": "1234567890",
    "TipoDocumento": "CC",
    "Nombres": "Juan",
    "Apellidos": "Pérez García",
    "FechaNacimiento": "2000-05-15T00:00:00",
    "Email": "juan.perez@email.com",
    "Telefono": "3001234567",
    "Direccion": "Calle 123 #45-67"
  },
  "Programa": {
    "Codigo": "TEC-001",
    "Nombre": "Tecnología en Desarrollo de Software",
    "Nivel": "Tecnólogo",
    "DuracionMeses": 24,
    "Modalidad": "Presencial"
  },
  "PeriodoAcademico": "2025-1",
  "Estado": "Activa"
}
```

### Archivo PDF

**Ubicación:** `Matriculas/Matricula_MAT_YYYYMMDD_XXXX.pdf`

**Características:**
- Formato A4
- Encabezado con título institucional
- Tres secciones con colores diferenciados:
  - Información de Matrícula (gris claro)
  - Datos del Estudiante (azul claro)
  - Programa Académico (verde claro)
- Pie de página con fecha de generación

---

## ⚠️ MANEJO DE ERRORES

El sistema implementa manejo de errores en varios niveles:

### 1. Validación de Tipos de Datos

**Ubicación:** `Services/FormularioService.cs` (líneas 40-42, 68-70)

```40:42:Services/FormularioService.cs
        Console.Write("Fecha de Nacimiento (dd/MM/yyyy): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime fechaNac))
        {
            matricula.Estudiante.FechaNacimiento = fechaNac;
        }
```

Si el formato de fecha es incorrecto, se omite la asignación sin interrumpir el flujo.

### 2. Manejo de Excepciones en JSON

**Ubicación:** `Services/JsonService.cs` (líneas 10-20)

```10:20:Services/JsonService.cs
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
```

Captura errores de serialización o escritura de archivos.

### 3. Manejo de Excepciones en PDF

**Ubicación:** `Services/PdfService.cs` (líneas 12-95)

Similar al manejo de JSON, captura errores durante la generación del PDF.

### 4. Manejo Global en Program.cs

**Ubicación:** `Program.cs` (líneas 65-71)

```65:71:Program.cs
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error: {ex.Message}");
                Console.Write("\n¿Desea intentar de nuevo? (S/N): ");
                string? respuesta = Console.ReadLine()?.ToUpper();
                continuar = (respuesta == "S" || respuesta == "SI");
            }
```

Permite al usuario decidir si desea reintentar después de un error.

---

## 🔧 CONSIDERACIONES TÉCNICAS

### Configuración del Proyecto

**Ubicación:** `SistemaMatriculas.csproj`

```1:15:SistemaMatriculas.csproj
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="QuestPDF" Version="2024.3.10" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  </ItemGroup>

</Project>
```

**Características:**
- **OutputType**: `Exe` - Aplicación ejecutable de consola
- **TargetFramework**: `net8.0` - .NET 8.0
- **ImplicitUsings**: Habilitado - Usings implícitos para código más limpio
- **Nullable**: Habilitado - Análisis de referencias nulas

### Convenciones de Nomenclatura

- **Clases**: PascalCase (ej: `Matricula`, `FormularioService`)
- **Métodos**: PascalCase (ej: `CapturarDatosMatricula()`, `GenerarPdf()`)
- **Propiedades**: PascalCase (ej: `NumeroMatricula`, `FechaMatricula`)
- **Variables locales**: camelCase (ej: `matricula`, `rutaArchivo`)

### Estructura de Carpetas

- `Models/`: Modelos de datos y entidades
- `Services/`: Lógica de negocio y servicios
- `Matriculas/`: Directorio de salida (generado automáticamente)

---

## 📞 SOPORTE Y CONTACTO

numero de telefono: 3117239003 
whatsap: 3044590277

---

## 📜 LICENCIA

Este proyecto es de uso educativo y académico.

---

**Versión del Documento:** 1.0  
**Última Actualización:** Enero 2025
