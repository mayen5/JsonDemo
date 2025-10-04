using System.Text.Json; // Biblioteca principal para manejar JSON en .NET
using JsonDemo.Models; // Importamos nuestros modelos (Persona, Ubicacion, etc.)

namespace JsonDemo.Services // Definimos el espacio de nombres para servicios
{
    /// <summary>
    /// Servicio para el manejo de operaciones JSON con archivos
    /// Esta clase se encarga de guardar y cargar datos en formato JSON
    /// </summary>
    public class JsonFileService
    {
        // Campo privado que guarda la configuración para serializar JSON
        // readonly significa que solo se puede asignar en el constructor
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Constructor que inicializa las opciones de serialización JSON
        /// Se ejecuta automáticamente cuando creamos una nueva instancia de la clase
        /// </summary>
        public JsonFileService()
        {
            // Creamos un objeto de configuración para personalizar cómo se genera el JSON
            _jsonOptions = new JsonSerializerOptions
            {
                // WriteIndented = true hace que el JSON se vea bonito con sangría
                // En lugar de todo en una línea, cada propiedad va en su propia línea
                WriteIndented = true, 

                // PropertyNamingPolicy define cómo se nombran las propiedades en JSON
                // CamelCase convierte "NombreCompleto" a "nombreCompleto" en el JSON
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase, 

                // Encoder permite caracteres especiales como acentos (á, é, í, ó, ú)
                // Sin esto, los acentos se convertirían en códigos raros como \u00e1
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        /// <summary>
        /// Guarda una lista de personas en un archivo JSON
        /// Método asíncrono - no bloquea la aplicación mientras guarda el archivo
        /// </summary>
        /// <param name="personas">Lista de personas a guardar</param>
        /// <param name="rutaArchivo">Ruta del archivo donde guardar (ej: "Data/personas.json")</param>
        /// <returns>True si se guardó exitosamente, false en caso contrario</returns>
        public async Task<bool> GuardarPersonasAsync(List<Persona> personas, string rutaArchivo)
        {
            try // Intentamos ejecutar el código, si algo falla, se va al catch
            {
                // Obtenemos la ruta del directorio donde queremos guardar el archivo
                // Si rutaArchivo es "Data/personas.json", directorio sería "Data"
                var directorio = Path.GetDirectoryName(rutaArchivo);
                
                // Verificamos si el directorio no está vacío Y si no existe
                if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
                {
                    // Si el directorio no existe, lo creamos automáticamente
                    Directory.CreateDirectory(directorio);
                }

                // SERIALIZACIÓN: Proceso de convertir objetos C# complejos a formato JSON (texto)
                // La serialización toma toda la jerarquía de objetos en memoria (Persona -> Ubicacion -> Pais, etc.)
                // y la convierte en una cadena de texto que sigue el formato JSON estándar
                // Esto es necesario porque los archivos solo pueden almacenar texto, no objetos de memoria
                var jsonString = JsonSerializer.Serialize(personas, _jsonOptions);
                
                // Guardamos el texto JSON en el archivo especificado
                // await significa "espera a que termine de guardar antes de continuar"
                await File.WriteAllTextAsync(rutaArchivo, jsonString);

                // Mostramos un mensaje de éxito al usuario
                Console.WriteLine($"Archivo guardado exitosamente: {rutaArchivo}");
                return true; // Retornamos true para indicar que todo salió bien
            }
            catch (Exception ex) // Si algo sale mal, capturamos el error aquí
            {
                // Mostramos el mensaje de error al usuario
                Console.WriteLine($"Error al guardar archivo: {ex.Message}");
                return false; // Retornamos false para indicar que hubo un problema
            }
        }

        /// <summary>
        /// Carga una lista de personas desde un archivo JSON
        /// Lee un archivo JSON y lo convierte de vuelta a objetos C#
        /// </summary>
        /// <param name="rutaArchivo">Ruta del archivo a cargar</param>
        /// <returns>Lista de personas cargadas o lista vacía si hay error</returns>
        public async Task<List<Persona>> CargarPersonasAsync(string rutaArchivo)
        {
            try // Intentamos cargar el archivo
            {
                // Primero verificamos si el archivo existe en el disco
                if (!File.Exists(rutaArchivo))
                {
                    // Si no existe, mostramos un mensaje y retornamos lista vacía
                    Console.WriteLine($"El archivo no existe: {rutaArchivo}");
                    return new List<Persona>(); // Lista vacía, no null
                }

                // Leemos todo el contenido del archivo como texto
                // await significa que esperamos a que termine de leer antes de continuar
                var jsonString = await File.ReadAllTextAsync(rutaArchivo);
                
                // DESERIALIZACIÓN: Proceso inverso a la serialización - convierte texto JSON a objetos C#
                // La deserialización toma la cadena JSON y la interpreta para recrear toda la estructura
                // de objetos en memoria (List<Persona> con todas sus propiedades anidadas)
                // Esto nos permite trabajar con los datos como objetos C# normales otra vez
                // El sistema automáticamente mapea las propiedades JSON a las propiedades de las clases
                var personas = JsonSerializer.Deserialize<List<Persona>>(jsonString, _jsonOptions);

                // Mostramos mensaje de éxito
                Console.WriteLine($"Archivo cargado exitosamente: {rutaArchivo}");
                
                // Retornamos las personas cargadas, o lista vacía si personas es null
                // El operador ?? significa "si es null, usa lo que está después"
                return personas ?? new List<Persona>();
            }
            catch (Exception ex) // Si algo sale mal durante la carga
            {
                // Mostramos el error y retornamos lista vacía (no null)
                Console.WriteLine($"Error al cargar archivo: {ex.Message}");
                return new List<Persona>();
            }
        }

        /// <summary>
        /// Convierte un objeto a JSON string formateado
        /// Método utilitario para convertir cualquier objeto a JSON
        /// </summary>
        /// <param name="objeto">Objeto a serializar (puede ser Persona, Lista, etc.)</param>
        /// <returns>JSON string formateado</returns>
        public string ConvertirAJson(object objeto)
        {
            try // Intentamos convertir el objeto
            {
                // SERIALIZACIÓN EN MEMORIA: Similar al proceso anterior pero solo en memoria
                // Este método no guarda en archivo, solo convierte el objeto a string JSON
                // Útil para debugging, logs, o envío de datos por red
                // Usamos las mismas opciones configuradas en el constructor
                return JsonSerializer.Serialize(objeto, _jsonOptions);
            }
            catch (Exception ex) // Si la conversión falla
            {
                // Mostramos el error al usuario
                Console.WriteLine($"Error al serializar objeto: {ex.Message}");
                
                // Retornamos un JSON vacío válido en lugar de null
                return "{}"; 
            }
        }

        /// <summary>
        /// Convierte un JSON string a objeto del tipo especificado
        /// Método genérico - puede convertir JSON a cualquier tipo de objeto
        /// </summary>
        /// <typeparam name="T">Tipo del objeto destino (ej: Persona, List<Persona>)</typeparam>
        /// <param name="jsonString">JSON string a deserializar</param>
        /// <returns>Objeto deserializado o valor por defecto si hay error</returns>
        public T? ConvertirDesdeJson<T>(string jsonString)
        {
            try // Intentamos convertir el JSON
            {
                // DESERIALIZACIÓN GENÉRICA: Convierte JSON a cualquier tipo especificado
                // El tipo T es un parámetro genérico que se define al llamar el método
                // Por ejemplo: ConvertirDesdeJson<Persona>(json) o ConvertirDesdeJson<List<string>>(json)
                // Esto hace que el método sea reutilizable para cualquier tipo de objeto
                // La deserialización usa reflection para mapear propiedades JSON a propiedades C#
                return JsonSerializer.Deserialize<T>(jsonString, _jsonOptions);
            }
            catch (Exception ex) // Si la conversión falla
            {
                // Mostramos el error
                Console.WriteLine($"Error al deserializar JSON: {ex.Message}");
                
                // Retornamos el valor por defecto del tipo T
                // Para objetos es null, para int es 0, para bool es false, etc.
                return default(T);
            }
        }
    }
}
