using ManagementApi.DTOs.Analytics;

namespace ManagementApi.Interfaces
{
    public interface IAnalyticsRepository
    {
        Task<IEnumerable<TelemetryHistoryDto>> GetTelemetryHistoryAsync(string deviceId, long startTime, long endTime, string? interval);
        Task<TelemetrySummaryDto> GetTelemetrySummaryAsync(string deviceId, long startTime, long endTime);
        Task<IEnumerable<AnomalyDto>> GetAnomaliesAsync(string? deviceId, string? status);
    }
}