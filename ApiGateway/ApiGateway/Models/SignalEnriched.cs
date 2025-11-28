namespace ApiGateway.Models
{
    public record SignalEnriched(
        int VehiculoId,       // DATO ENRIQUECIDO (Viene de Redis)
        string DeviceId,
        double Lat,
        double Lon,
        double Velocidad,
        string EventType,
        long TimestampMs      // Unix Epoch para procesamiento rápido
    );
}