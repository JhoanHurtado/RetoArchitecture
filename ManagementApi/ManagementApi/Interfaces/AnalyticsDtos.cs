namespace ManagementApi.DTOs.Analytics;

/// <summary>
/// Representa un punto de datos en una serie de tiempo de telemetría.
/// </summary>
public class TelemetryHistoryDto
{
    public long Timestamp { get; set; }
    public double Value { get; set; }
    public string MetricName { get; set; }
    public string Unit { get; set; }
}

/// <summary>
/// Representa un resumen estadístico de la telemetría en un período.
/// </summary>
public class TelemetrySummaryDto
{
    public long TotalRecords { get; set; }
    public double AverageValue { get; set; }
    public double MinValue { get; set; }
    public double MaxValue { get; set; }
}

/// <summary>
/// Representa una anomalía detectada.
/// </summary>
public class AnomalyDto
{
    public string AnomalyId { get; set; }
    public string DeviceId { get; set; }
    public string Metric { get; set; }
    public long DetectedAt { get; set; }
    public string Severity { get; set; }
    public string Status { get; set; }
}
