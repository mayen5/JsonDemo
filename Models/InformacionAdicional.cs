using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa información adicional del condado
    /// </summary>
    public class InformacionAdicional
    {
        /// <summary>
        /// Fecha de fundación del condado
        /// </summary>
        [JsonPropertyName("fechaFundacion")]
        public DateTime? FechaFundacion { get; set; }

        /// <summary>
        /// Altitud promedio en metros
        /// </summary>
        [JsonPropertyName("altitudPromedio")]
        public double AltitudPromedio { get; set; }

        /// <summary>
        /// Zona horaria
        /// </summary>
        [JsonPropertyName("zonaHoraria")]
        public string ZonaHoraria { get; set; } = string.Empty;

        /// <summary>
        /// Principales industrias del condado
        /// </summary>
        [JsonPropertyName("industriasPrincipales")]
        public List<string> IndustriasPrincipales { get; set; } = new List<string>();

        /// <summary>
        /// Sitios turísticos destacados
        /// </summary>
        [JsonPropertyName("sitiosTuristicos")]
        public List<string> SitiosTuristicos { get; set; } = new List<string>();

        /// <summary>
        /// Clima predominante
        /// </summary>
        [JsonPropertyName("clima")]
        public string Clima { get; set; } = string.Empty;

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"Zona: {ZonaHoraria}, Clima: {Clima}";
        }
    }
}