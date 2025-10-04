using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa coordenadas geográficas
    /// </summary>
    public class Coordenadas
    {
        /// <summary>
        /// Latitud en grados decimales
        /// </summary>
        [JsonPropertyName("latitud")]
        public double Latitud { get; set; }

        /// <summary>
        /// Longitud en grados decimales
        /// </summary>
        [JsonPropertyName("longitud")]
        public double Longitud { get; set; }

        /// <summary>
        /// Altitud en metros sobre el nivel del mar
        /// </summary>
        [JsonPropertyName("altitud")]
        public double? Altitud { get; set; }

        /// <summary>
        /// Precisión de las coordenadas en metros
        /// </summary>
        [JsonPropertyName("precision")]
        public double? Precision { get; set; }

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"({Latitud:F6}, {Longitud:F6})";
        }
    }
}