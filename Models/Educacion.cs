using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa la información educativa de una persona
    /// </summary>
    public class Educacion
    {
        /// <summary>
        /// Nivel educativo más alto alcanzado
        /// </summary>
        [JsonPropertyName("nivelEducativo")]
        public string NivelEducativo { get; set; } = string.Empty;

        /// <summary>
        /// Título o grado obtenido
        /// </summary>
        [JsonPropertyName("titulo")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Institución educativa
        /// </summary>
        [JsonPropertyName("institucion")]
        public string Institucion { get; set; } = string.Empty;

        /// <summary>
        /// Campo de estudio
        /// </summary>
        [JsonPropertyName("campoEstudio")]
        public string CampoEstudio { get; set; } = string.Empty;

        /// <summary>
        /// Año de graduación
        /// </summary>
        [JsonPropertyName("anoGraduacion")]
        public int? AnoGraduacion { get; set; }

        /// <summary>
        /// Promedio de calificaciones (GPA)
        /// </summary>
        [JsonPropertyName("gpa")]
        public double? Gpa { get; set; }

        /// <summary>
        /// Lista de certificaciones adicionales
        /// </summary>
        [JsonPropertyName("certificaciones")]
        public List<string> Certificaciones { get; set; } = new List<string>();

        /// <summary>
        /// Indica si estudió en el extranjero
        /// </summary>
        [JsonPropertyName("estudioExtranjero")]
        public bool EstudioExtranjero { get; set; }

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"{Titulo} - {Institucion} ({AnoGraduacion})";
        }
    }
}