using System.Text.Json.Serialization;

namespace Rules.Sync.Service.Models;


/// <summary>
/// Representa un evento de cambio de datos (Change Data Capture) consumido desde Kafka.
/// </summary>
/// <typeparam name="T">El tipo de la entidad que cambió (ej. RuleDefinition, VehicleInfo).</typeparam>
public class ChangeEvent<T>
{
    // Mapea la propiedad exacta que viene del JSON
    [JsonPropertyName("Operation")]
    public string Operation { get; set; }

    [JsonPropertyName("Payload")]
    public T Payload { get; set; }
}

