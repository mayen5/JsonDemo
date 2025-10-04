using System.Text.Json.Serialization;

namespace JsonDemo.Models
{
    /// <summary>
    /// Modelo que representa la información profesional de una persona
    /// </summary>
    public class InformacionProfesional
    {
        /// <summary>
        /// Cargo o puesto de trabajo
        /// </summary>
        [JsonPropertyName("cargo")]
        public string Cargo { get; set; } = string.Empty;

        /// <summary>
        /// Empresa donde trabaja
        /// </summary>
        [JsonPropertyName("empresa")]
        public string Empresa { get; set; } = string.Empty;

        /// <summary>
        /// Industria o sector
        /// </summary>
        [JsonPropertyName("industria")]
        public string Industria { get; set; } = string.Empty;

        /// <summary>
        /// Salario anual en USD
        /// </summary>
        [JsonPropertyName("salarioAnual")]
        public decimal? SalarioAnual { get; set; }

        /// <summary>
        /// Años de experiencia
        /// </summary>
        [JsonPropertyName("anosExperiencia")]
        public int AnosExperiencia { get; set; }

        /// <summary>
        /// Lista de habilidades
        /// </summary>
        [JsonPropertyName("habilidades")]
        public List<string> Habilidades { get; set; } = new List<string>();

        /// <summary>
        /// Educación formal
        /// </summary>
        [JsonPropertyName("educacion")]
        public Educacion Educacion { get; set; } = new Educacion();

        /// <summary>
        /// Fecha de inicio en el trabajo actual
        /// </summary>
        [JsonPropertyName("fechaInicioTrabajo")]
        public DateTime? FechaInicioTrabajo { get; set; }

        /// <summary>
        /// Indica si trabaja de forma remota
        /// </summary>
        [JsonPropertyName("trabajoRemoto")]
        public bool TrabajoRemoto { get; set; }

        /// <summary>
        /// Convierte el objeto a una representación de cadena
        /// </summary>
        /// <returns>Representación en cadena del objeto</returns>
        public override string ToString()
        {
            return $"{Cargo} en {Empresa} ({Industria})";
        }
    }
}