using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa un estado o provincia
    /// </summary>
    public class Estado
    {
        /// <summary>
        /// Identificador único del estado
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Código del estado (ej: CA, TX, NY)
        /// </summary>
        [JsonPropertyName("codigo")]
        public string Codigo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del estado
        /// </summary>
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Capital del estado
        /// </summary>
        [JsonPropertyName("capital")]
        public string Capital { get; set; } = string.Empty;

        /// <summary>
        /// Población aproximada del estado
        /// </summary>
        [JsonPropertyName("poblacion")]
        public long Poblacion { get; set; }

        /// <summary>
        /// Lista de condados del estado
        /// </summary>
        [JsonPropertyName("condados")]
        public List<Condado> Condados { get; set; } = new List<Condado>();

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