using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa una persona para demostración de serialización JSON
    /// </summary>
    public class Persona
    {
        /// <summary>
        /// Identificador único de la persona
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Nombre de la persona
        /// </summary>
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellido de la persona
        /// </summary>
        [JsonPropertyName("apellido")]
        public string Apellido { get; set; } = string.Empty;

        /// <summary>
        /// Edad de la persona
        /// </summary>
        [JsonPropertyName("edad")]
        public int Edad { get; set; }

        /// <summary>
        /// Email de la persona
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de registro
        /// </summary>
        [JsonPropertyName("fechaRegistro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        /// <summary>
        /// Indica si la persona está activa
        /// </summary>
        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;

        /// <summary>
        /// Lista de teléfonos de contacto
        /// </summary>
        [JsonPropertyName("telefonos")]
        public List<string> Telefonos { get; set; } = new List<string>();

        /// <summary>
        /// Ubicación geográfica completa de la persona
        /// </summary>
        [JsonPropertyName("ubicacion")]
        public Ubicacion Ubicacion { get; set; } = new Ubicacion();

        /// <summary>
        /// Información profesional de la persona
        /// </summary>
        [JsonPropertyName("informacionProfesional")]
        public InformacionProfesional InformacionProfesional { get; set; } = new InformacionProfesional();

        /// <summary>
        /// Obtiene el nombre completo de la persona
        /// </summary>
        /// <returns>Nombre completo concatenado</returns>
        public string NombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"{NombreCompleto()} - {Email} (ID: {Id}) - {Ubicacion.Estado.Nombre}, {Ubicacion.Pais.Nombre}";
        }
    }
}