using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa un condado
    /// </summary>
    public class Condado
    {
        /// <summary>
        /// Identificador único del condado
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Nombre del condado
        /// </summary>
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Sede del condado (ciudad principal)
        /// </summary>
        [JsonPropertyName("sede")]
        public string Sede { get; set; } = string.Empty;

        /// <summary>
        /// Área del condado en kilómetros cuadrados
        /// </summary>
        [JsonPropertyName("area")]
        public double Area { get; set; }

        /// <summary>
        /// Población del condado
        /// </summary>
        [JsonPropertyName("poblacion")]
        public int Poblacion { get; set; }

        /// <summary>
        /// Código postal principal del condado
        /// </summary>
        [JsonPropertyName("codigoPostal")]
        public string CodigoPostal { get; set; } = string.Empty;

        /// <summary>
        /// Información adicional del condado
        /// </summary>
        [JsonPropertyName("informacionAdicional")]
        public InformacionAdicional InformacionAdicional { get; set; } = new InformacionAdicional();

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"{Nombre} - {Sede}";
        }
    }
}