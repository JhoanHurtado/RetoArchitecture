using System.Text.Json.Serialization;

namespace Action.Orchestrator.Models
{
    // Modelo para el comando de acción consumido desde Kafka.
    // Este evento es emitido por el Stream Processor al detectar una anomalía.
    public class ActionCommand
    {
        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; }
        
        [JsonPropertyName("anomalyType")]
        public string AnomalyType { get; set; }
        
        [JsonPropertyName("severity")]
        public string Severity { get; set; }
        
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
    }
}