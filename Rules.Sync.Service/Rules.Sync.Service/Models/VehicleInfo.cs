using System.Text.Json.Serialization;

namespace Rules.Sync.Service.Models;

// Modelo para la información del vehículo que se cacheará en Redis
public class VehicleInfo
{
    [JsonPropertyName("vehiculoId")]
    public int VehiculoId { get; set; }

    [JsonPropertyName("deviceId")]
    public string DeviceId { get; set; }

    [JsonPropertyName("placa")]
    public string Placa { get; set; }
    [JsonPropertyName("deviceType")]
    public string DeviceType { get; set; } // Ej: "GPS", "VIDEO", "SENSOR_TEMP"
}
