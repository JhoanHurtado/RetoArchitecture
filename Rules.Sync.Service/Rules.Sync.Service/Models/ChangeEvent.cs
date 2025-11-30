using System.Text.Json.Serialization;

namespace Rules.Sync.Service.Models;

/// <summary>
/// Representa un evento de cambio de datos (Change Data Capture) consumido desde Kafka.
/// </summary>
/// <typeparam name="T">El tipo de la entidad que cambió (ej. RuleDefinition, VehicleInfo).</typeparam>
public class ChangeEvent<T>
{
    // Operación: 'c' para crear (create), 'u' para actualizar (update), 'd' para eliminar (delete).
    [JsonPropertyName("op")]
    public string Operation { get; set; }

    // Los datos de la entidad. Para 'delete', esto podría contener solo el ID.
    [JsonPropertyName("payload")]
    public T Payload { get; set; }
}
