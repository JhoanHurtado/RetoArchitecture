using ManagementApi.DTOs.Analytics;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers
{
    /// <summary>
    /// Endpoints para visualización analítica y consultas históricas.
    /// </summary>
    /// <remarks>
    /// Estos endpoints están optimizados para consultas pesadas contra un Data Lake.
    /// </remarks>
    [ApiController]
    [Route("management/v1/analytics")]
    [Authorize(Roles = "ADMINISTRATOR")] // Todos los roles con acceso pueden ver analíticas
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsService _analyticsService;

        public AnalyticsController(AnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        /// <summary>
        /// Obtiene el historial de telemetría para un dispositivo en un rango de tiempo.
        /// </summary>
        /// <param name="deviceId">ID del dispositivo a consultar.</param>
        /// <param name="startTime">Fecha de inicio del rango (Unix Epoch en milisegundos).</param>
        /// <param name="endTime">Fecha de fin del rango (Unix Epoch en milisegundos).</param>
        /// <param name="interval">Opcional. Agregación de tiempo (ej. "1h", "1d").</param>
        [HttpGet("telemetry/history")]
        public async Task<IActionResult> GetTelemetryHistory([FromQuery] string deviceId, [FromQuery] long startTime, [FromQuery] long endTime, [FromQuery] string? interval)
        {
            // Validar que el rango de tiempo (endTime - startTime) no sea excesivo.
            var history = await _analyticsService.GetTelemetryHistoryAsync(deviceId, startTime, endTime, interval);
            return Ok(history);
        }

        /// <summary>
        /// Obtiene un resumen estadístico de la telemetría para un dispositivo.
        /// </summary>
        /// <param name="deviceId">ID del dispositivo a consultar.</param>
        /// <param name="startTime">Fecha de inicio del rango (Unix Epoch en milisegundos).</param>
        /// <param name="endTime">Fecha de fin del rango (Unix Epoch en milisegundos).</param>
        [HttpGet("telemetry/summary")]
        public async Task<IActionResult> GetTelemetrySummary([FromQuery] string deviceId, [FromQuery] long startTime, [FromQuery] long endTime)
        {
            var summary = await _analyticsService.GetTelemetrySummaryAsync(deviceId, startTime, endTime);
            return Ok(summary);
        }

        /// <summary>
        /// Obtiene una lista de anomalías detectadas.
        /// </summary>
        /// <param name="deviceId">Opcional. Filtrar por ID de dispositivo.</param>
        /// <param name="status">Opcional. Filtrar por estado de la anomalía (ej. "PENDING", "RESOLVED").</param>
        [HttpGet("anomalies/list")]
        public async Task<IActionResult> GetAnomalies([FromQuery] string? deviceId, [FromQuery] string? status)
        {
            var anomalies = await _analyticsService.GetAnomaliesAsync(deviceId, status);
            return Ok(anomalies);
        }
    }
}