using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa un país
    /// </summary>
    public class Pais
    {
        /// <summary>
        /// Código ISO del país (ej: US, MX, CA)
        /// </summary>
        [JsonPropertyName("codigo")]
        public string Codigo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del país
        /// </summary>
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Código telefónico del país (ej: +1, +52)
        /// </summary>
        [JsonPropertyName("codigoTelefonico")]
        public string CodigoTelefonico { get; set; } = string.Empty;

        /// <summary>
        /// Moneda del país
        /// </summary>
        [JsonPropertyName("moneda")]
        public string Moneda { get; set; } = string.Empty;

        /// <summary>
        /// Lista de estados/provincias del país
        /// </summary>
        [JsonPropertyName("estados")]
        public List<Estado> Estados { get; set; } = new List<Estado>();

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"{Nombre} ({Codigo})";
        }
    }
}