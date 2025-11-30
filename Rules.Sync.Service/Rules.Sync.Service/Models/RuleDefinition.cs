using System.Text.Json.Serialization;

namespace Rules.Sync.Service.Models
{
    // Modelo para la definición de una regla de negocio.
    public class RuleDefinition
    {
        [JsonPropertyName("ruleId")]
        public string RuleId { get; set; }

        [JsonPropertyName("vehiculoId")]
        public int VehiculoId { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        [JsonPropertyName("condition")]
        public string Condition { get; set; } // Ej: "temperature > 90 AND humidity < 10"
        
        [JsonPropertyName("actionCommand")]
        public string ActionCommand { get; set; } // El CommandType que debe emitir si se cumple
        
        [JsonPropertyName("severityLevel")]
        public string SeverityLevel { get; set; } // Ej: "CRITICAL", "WARNING"
        
        [JsonPropertyName("version")]
        public int Version { get; set; }
        
        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
    }
}