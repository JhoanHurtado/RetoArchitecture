using ManagementApi.DTOs.Analytics;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class AnalyticsService
{
    private readonly IAnalyticsRepository _analyticsRepository;

    public AnalyticsService(IAnalyticsRepository analyticsRepository)
    {
        _analyticsRepository = analyticsRepository;
    }

    public Task<IEnumerable<TelemetryHistoryDto>> GetTelemetryHistoryAsync(string deviceId, long startTime, long endTime, string? interval)
    {
        return _analyticsRepository.GetTelemetryHistoryAsync(deviceId, startTime, endTime, interval);
    }

    public Task<TelemetrySummaryDto> GetTelemetrySummaryAsync(string deviceId, long startTime, long endTime)
    {
        return _analyticsRepository.GetTelemetrySummaryAsync(deviceId, startTime, endTime);
    }

    public Task<IEnumerable<AnomalyDto>> GetAnomaliesAsync(string? deviceId, string? status)
    {
        return _analyticsRepository.GetAnomaliesAsync(deviceId, status);
    }
}
