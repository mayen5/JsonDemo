using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa la ubicación completa de una persona
    /// </summary>
    public class Ubicacion
    {
        /// <summary>
        /// País de residencia
        /// </summary>
        [JsonPropertyName("pais")]
        public Pais Pais { get; set; } = new Pais();

        /// <summary>
        /// Estado o provincia de residencia
        /// </summary>
        [JsonPropertyName("estado")]
        public Estado Estado { get; set; } = new Estado();

        /// <summary>
        /// Condado de residencia
        /// </summary>
        [JsonPropertyName("condado")]
        public Condado Condado { get; set; } = new Condado();

        /// <summary>
        /// Dirección específica
        /// </summary>
        [JsonPropertyName("direccion")]
        public string Direccion { get; set; } = string.Empty;

        /// <summary>
        /// Código postal
        /// </summary>
        [JsonPropertyName("codigoPostal")]
        public string CodigoPostal { get; set; } = string.Empty;

        /// <summary>
        /// Coordenadas geográficas
        /// </summary>
        [JsonPropertyName("coordenadas")]
        public Coordenadas Coordenadas { get; set; } = new Coordenadas();

        /// <summary>
        /// Obtiene la ubicación completa como texto
        /// </summary>
        /// <returns>Ubicación completa formateada</returns>
        public string UbicacionCompleta()
        {
            return $"{Direccion}, {Condado.Nombre}, {Estado.Nombre}, {Pais.Nombre}";
        }

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return UbicacionCompleta();
        }
    }
}