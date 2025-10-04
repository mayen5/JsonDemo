using System;
using System.Text.Json;
using JsonDemo.Models;
using JsonDemo.Services;
using JsonDemo.Data;

namespace JsonDemo
{
    /// <summary>
    /// Clase principal del programa de demostración de manejo de JSON
    /// </summary>
    public class Program
    {
        private static readonly JsonFileService _jsonService = new();
        private const string ARCHIVO_PERSONAS = "Data/personas.json";
        private static List<Persona> _personas = new();

        /// <summary>
        /// Punto de entrada principal de la aplicación
        /// </summary>
        /// <param name="args">Argumentos de línea de comandos</param>
        public static async Task Main(string[] args)
        {
            Console.WriteLine("Demo de Manejo de Archivos JSON en .NET 8");
            Console.WriteLine("============================================");
            Console.WriteLine();

            bool continuar = true;
            while (continuar)
            {
                continuar = await MostrarMenu();
            }

            Console.WriteLine();
            Console.WriteLine("¡Gracias por usar la demo de JSON!");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        /// <summary>
        /// Muestra el menú principal y procesa la opción seleccionada
        /// </summary>
        /// <returns>True si debe continuar, False para salir</returns>
        private static async Task<bool> MostrarMenu()
        {
            Console.WriteLine("\n================= MENÚ PRINCIPAL =================");
            Console.WriteLine("1. Crear datos de ejemplo");
            Console.WriteLine("2. Cargar personas desde archivo JSON");
            Console.WriteLine("3. Guardar personas en archivo JSON");
            Console.WriteLine("4. Mostrar personas actuales");
            Console.WriteLine("5. Agregar nueva persona aleatoria");
            Console.WriteLine("6. Serializar/Deserializar persona individual");
            Console.WriteLine("7. Mostrar estadísticas");
            Console.WriteLine("8. Ejecutar demo completa (todas las opciones)");
            Console.WriteLine("9. Salir");
            Console.WriteLine("==================================================");
            Console.Write("Selecciona una opción (1-9): ");

            string? opcion = Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1":
                        await CrearDatosEjemplo();
                        break;
                    case "2":
                        await CargarPersonasDesdeArchivo();
                        break;
                    case "3":
                        await GuardarPersonasEnArchivo();
                        break;
                    case "4":
                        MostrarPersonasActuales();
                        break;
                    case "5":
                        AgregarPersonaAleatoria();
                        break;
                    case "6":
                        await DemostrarSerializacionIndividual();
                        break;
                    case "7":
                        MostrarEstadisticasActuales();
                        break;
                    case "8":
                        await EjecutarDemoCompleta();
                        break;
                    case "9":
                        return false;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, selecciona una opción del 1 al 9.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            return true;
        }

        /// <summary>
        /// Crea datos de ejemplo
        /// </summary>
        private static async Task CrearDatosEjemplo()
        {
            Console.WriteLine("\n1. Creando datos de ejemplo...");
            _personas = DatosDemo.ObtenerPersonasEjemplo();
            MostrarPersonas(_personas, "Personas de ejemplo creadas");
        }

        /// <summary>
        /// Carga personas desde archivo JSON
        /// </summary>
        private static async Task CargarPersonasDesdeArchivo()
        {
            Console.WriteLine("\n2. Cargando personas desde archivo JSON...");
            _personas = await _jsonService.CargarPersonasAsync(ARCHIVO_PERSONAS);
            MostrarPersonas(_personas, "Personas cargadas desde archivo");
        }

        /// <summary>
        /// Guarda personas en archivo JSON
        /// </summary>
        private static async Task GuardarPersonasEnArchivo()
        {
            Console.WriteLine("\n3. Guardando personas en archivo JSON...");
            if (_personas.Count == 0)
            {
                Console.WriteLine("No hay personas para guardar. Primero crea datos de ejemplo o carga desde archivo.");
                return;
            }

            await _jsonService.GuardarPersonasAsync(_personas, ARCHIVO_PERSONAS);
            Console.WriteLine($"Se han guardado {_personas.Count} personas en el archivo {ARCHIVO_PERSONAS}");
        }

        /// <summary>
        /// Muestra las personas actuales en memoria
        /// </summary>
        private static void MostrarPersonasActuales()
        {
            Console.WriteLine("\n4. Mostrando personas actuales...");
            MostrarPersonas(_personas, "Personas en memoria");
        }

        /// <summary>
        /// Agrega una nueva persona aleatoria
        /// </summary>
        private static void AgregarPersonaAleatoria()
        {
            Console.WriteLine("\n5. Agregando nueva persona aleatoria...");
            var nuevaPersona = DatosDemo.CrearPersonaAleatoria(_personas.Count + 1);
            _personas.Add(nuevaPersona);
            Console.WriteLine($"Persona agregada: {nuevaPersona}");
            Console.WriteLine($"Total de personas en memoria: {_personas.Count}");
        }

        /// <summary>
        /// Demuestra serialización y deserialización individual
        /// </summary>
        private static async Task DemostrarSerializacionIndividual()
        {
            Console.WriteLine("\n6. Demostrando serialización individual...");
            
            if (_personas.Count == 0)
            {
                Console.WriteLine("No hay personas disponibles. Creando una persona de ejemplo...");
                var personaEjemplo = DatosDemo.CrearPersonaAleatoria(1);
                _personas.Add(personaEjemplo);
            }

            var persona = _personas.First();
            Console.WriteLine($"Persona seleccionada: {persona}");
            
            var jsonPersona = _jsonService.ConvertirAJson(persona);
            Console.WriteLine("\nJSON generado:");
            Console.WriteLine(jsonPersona);

            var personaDeserializada = _jsonService.ConvertirDesdeJson<Persona>(jsonPersona);
            Console.WriteLine($"\nPersona deserializada: {personaDeserializada}");
        }

        /// <summary>
        /// Muestra estadísticas de las personas actuales
        /// </summary>
        private static void MostrarEstadisticasActuales()
        {
            Console.WriteLine("\n7. Mostrando estadísticas...");
            MostrarEstadisticas(_personas);
        }

        /// <summary>
        /// Ejecuta la demostración completa (comportamiento original)
        /// </summary>
        private static async Task EjecutarDemoCompleta()
        {
            Console.WriteLine("\n8. Ejecutando demo completa...");
            
            // 1. Crear datos de ejemplo
            Console.WriteLine("1. Creando datos de ejemplo...");
            _personas = DatosDemo.ObtenerPersonasEjemplo();
            MostrarPersonas(_personas, "Personas de ejemplo");

            // 2. Guardar en archivo JSON
            Console.WriteLine();
            Console.WriteLine("2. Guardando personas en archivo JSON...");
            await _jsonService.GuardarPersonasAsync(_personas, ARCHIVO_PERSONAS);

            // 3. Cargar desde archivo JSON
            Console.WriteLine();
            Console.WriteLine("3. Cargando personas desde archivo JSON...");
            var personasCargadas = await _jsonService.CargarPersonasAsync(ARCHIVO_PERSONAS);
            MostrarPersonas(personasCargadas, "Personas cargadas desde archivo");

            // 4. Demostrar serialización/deserialización individual
            Console.WriteLine();
            Console.WriteLine("4. Demostrando serialización individual...");
            var personaNueva = DatosDemo.CrearPersonaAleatoria(6);
            Console.WriteLine($"Persona creada: {personaNueva}");
            
            var jsonPersona = _jsonService.ConvertirAJson(personaNueva);
            Console.WriteLine("JSON generado:");
            Console.WriteLine(jsonPersona);

            var personaDeserializada = _jsonService.ConvertirDesdeJson<Persona>(jsonPersona);
            Console.WriteLine($"Persona deserializada: {personaDeserializada}");

            // 5. Agregar nueva persona y guardar
            Console.WriteLine();
            Console.WriteLine("5. Agregando nueva persona y guardando...");
            personasCargadas.Add(personaNueva);
            await _jsonService.GuardarPersonasAsync(personasCargadas, ARCHIVO_PERSONAS);

            // 6. Mostrar estadísticas
            Console.WriteLine();
            Console.WriteLine("6. Estadísticas finales:");
            MostrarEstadisticas(personasCargadas);

            // Actualizar la lista en memoria
            _personas = personasCargadas;
        }

        /// <summary>
        /// Muestra una lista de personas en la consola
        /// </summary>
        /// <param name="personas">Lista de personas a mostrar</param>
        /// <param name="titulo">Título de la sección</param>
        private static void MostrarPersonas(List<Persona> personas, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (personas.Count == 0)
            {
                Console.WriteLine("No hay personas para mostrar.");
                return;
            }

            foreach (var persona in personas)
            {
                var estado = persona.Activo ? "Activo" : "Inactivo";
                Console.WriteLine($"{persona} | Edad: {persona.Edad} | Teléfonos: {persona.Telefonos.Count} | Estado: {estado} ");
            }
            Console.WriteLine($"Total: {personas.Count} personas");
        }

        /// <summary>
        /// Muestra estadísticas de las personas
        /// </summary>
        /// <param name="personas">Lista de personas para calcular estadísticas</param>
        private static void MostrarEstadisticas(List<Persona> personas)
        {
            if (personas.Count == 0)
            {
                Console.WriteLine("No hay datos para mostrar estadísticas.");
                return;
            }

            var activos = personas.Count(p => p.Activo);
            var inactivos = personas.Count(p => !p.Activo);
            var edadPromedio = personas.Average(p => p.Edad);
            var totalTelefonos = personas.Sum(p => p.Telefonos.Count);

            Console.WriteLine($"Total de personas: {personas.Count}");
            Console.WriteLine($"Activos: {activos}");
            Console.WriteLine($"Inactivos: {inactivos}");
            Console.WriteLine($"Edad promedio: {edadPromedio:F1} años");
            Console.WriteLine($"Total de teléfonos: {totalTelefonos}");
        }
    }
}
