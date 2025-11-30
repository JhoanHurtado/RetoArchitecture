namespace Rules.Sync.Service.Models;

/// <summary>
/// Representa el evento genérico que se recibe desde el tópico de dispositivos.
/// </summary>
public class DeviceEvent
{
    public string EventType { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public DeviceInfoPayload Payload { get; set; } = new();
}

/// <summary>
/// Contiene la información relevante del dispositivo y su vehículo asociado.
/// </summary>
public class DeviceInfoPayload
{
    public string DeviceId { get; set; } = string.Empty;
    public bool? Activo { get; set; }
    public int? VehiculoId { get; set; }
    public string? Placa { get; set; }
}