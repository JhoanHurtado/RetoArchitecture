using System.Text.Json.Serialization;

namespace Rules.Sync.Service.Models;

/// <summary>
/// Modelo para la información del vehículo que se cacheará en Redis.
/// Coincide con la estructura de los mensajes Kafka.
/// </summary>
public class VehicleInfo
{
    [JsonPropertyName("vehiculoId")]
    public int VehiculoId { get; set; }

    [JsonPropertyName("placa")]
    public string Placa { get; set; }

    [JsonPropertyName("propietarioId")]
    public int PropietarioId { get; set; }
}