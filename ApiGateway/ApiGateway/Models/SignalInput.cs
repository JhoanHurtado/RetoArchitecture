using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Models
{
    public record SignalInput(
        [Required] string DeviceId,   // ID físico (IMEI/Serial)
        [Range(-90, 90)] double Lat,
        [Range(-180, 180)] double Lon,
        [Range(0, 200)] double Velocidad,
        [Required] string EventType,  // TELEMETRY, PANIC, STOP
        DateTime? Timestamp           // Opcional, si no viene se pone el actual
    );
}