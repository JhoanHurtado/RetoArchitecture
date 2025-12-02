using ManagementApi.DTOs.Analytics;
using ManagementApi.Interfaces;
using Trino.Data.ADO.Server;
// using Trino.Data.ADO.Server; // Usamos la librería ADO.NET correcta
namespace ManagementApi.Repositories;

/// <summary>
/// Implementación del repositorio de analíticas que consulta un Data Lake usando Trino.
/// </summary>
public class DataLakeAnalyticsRepository : IAnalyticsRepository
{
    private readonly string _trinoServerUrl;
    private readonly string _trinoCatalog;
    private readonly string _trinoSchema;
    private readonly ILogger<DataLakeAnalyticsRepository> _logger;

    // Inyectamos IHttpClientFactory para crear clientes HTTP de forma eficiente.
    public DataLakeAnalyticsRepository(IConfiguration configuration, ILogger<DataLakeAnalyticsRepository> logger)
    {
        _logger = logger;
        _trinoServerUrl = configuration["Trino:ServerUrl"]!;
        // Asumimos que los datos están en el catálogo 'iceberg' y el esquema 'ccs_datalake'
        // Esto debe coincidir con cómo configuraste Trino y tus tablas.
        _trinoCatalog = "iceberg";
        _trinoSchema = "ccs_datalake";
    }

    public async Task<IEnumerable<TelemetryHistoryDto>> GetTelemetryHistoryAsync(string deviceId, long startTime, long endTime, string? interval)
    {
        // Asumimos que la tabla en Athena se llama 'telemetry_raw'
        // y tiene columnas: device_id, timestamp, metric_name, value, unit.
        // ¡IMPORTANTE! Las consultas SQL son sensibles a inyección si no se sanitizan las entradas.
        // En un entorno de producción, valida y sanitiza 'deviceId' y 'interval'.
        var query = $@"
            SELECT timestamp, value, metric_name, unit
            FROM {_trinoCatalog}.{_trinoSchema}.telemetry_raw
            WHERE device_id = '{deviceId}'
            AND ""timestamp"" BETWEEN {startTime} AND {endTime} -- timestamp es una palabra reservada, por eso las comillas
            ORDER BY ""timestamp"" ASC;
        ";

        return await ExecuteQueryAndParseResultsAsync(query, data => new TelemetryHistoryDto
        {
            Timestamp = Convert.ToInt64(data[0]),
            Value = Convert.ToDouble(data[1]),
            MetricName = data[2]?.ToString() ?? string.Empty,
            Unit = data[3]?.ToString() ?? string.Empty
        });
    }

    public async Task<TelemetrySummaryDto> GetTelemetrySummaryAsync(string deviceId, long startTime, long endTime)
    {
        var query = $@"
            SELECT
                COUNT(*) as total_records,
                AVG(value) as average_value,
                MIN(value) as min_value,
                MAX(value) as max_value
            FROM {_trinoCatalog}.{_trinoSchema}.telemetry_raw
            WHERE device_id = '{deviceId}'
            AND ""timestamp"" BETWEEN {startTime} AND {endTime}; -- timestamp es una palabra reservada
        ";

        var results = await ExecuteQueryAndParseResultsAsync(query, data => new TelemetrySummaryDto
        {
            TotalRecords = Convert.ToInt64(data[0]),
            AverageValue = data[1] != null ? Convert.ToDouble(data[1]) : 0.0,
            MinValue = data[2] != null ? Convert.ToDouble(data[2]) : 0.0,
            MaxValue = data[3] != null ? Convert.ToDouble(data[3]) : 0.0
        });

        // La consulta de agregación debería devolver una sola fila.
        return results.FirstOrDefault() ?? new TelemetrySummaryDto();
    }

    public async Task<IEnumerable<AnomalyDto>> GetAnomaliesAsync(string? deviceId, string? status)
    {
        var whereClauses = new List<string>();
        if (!string.IsNullOrEmpty(deviceId))
        {
            whereClauses.Add($"device_id = '{deviceId}'");
        }
        if (!string.IsNullOrEmpty(status))
        {
            whereClauses.Add($"status = '{status}'");
        }

        var whereSql = whereClauses.Any() ? $"WHERE {string.Join(" AND ", whereClauses)}" : "";

        var query = $@"SELECT anomaly_id, device_id, metric, detected_at, severity, status FROM {_trinoCatalog}.{_trinoSchema}.anomalies {whereSql};";

        return await ExecuteQueryAndParseResultsAsync(query, data => new AnomalyDto
        {
            AnomalyId = data[0]?.ToString() ?? string.Empty,
            DeviceId = data[1]?.ToString() ?? string.Empty,
            Metric = data[2]?.ToString() ?? string.Empty,
            DetectedAt = Convert.ToInt64(data[3]),
            Severity = data[4]?.ToString() ?? string.Empty,
            Status = data[5]?.ToString() ?? string.Empty
        });
    }

    /// <summary>
    /// Método genérico para ejecutar una consulta en Trino y parsear los resultados.
    /// </summary>
    private async Task<IEnumerable<T>> ExecuteQueryAndParseResultsAsync<T>(string queryString, Func<object[], T> rowParser)
    {
        var results = new List<T>();
        // Construimos la cadena de conexión para el proveedor ADO.NET
        // var connectionString = $"Server={_trinoServerUrl};User=ccs-user;Catalog={_trinoCatalog};Schema={_trinoSchema}";

        var properties = new TrinoConnectionProperties()
        {
            Server = new Uri(_trinoServerUrl),
            User = "ccs-user",
            Catalog = _trinoCatalog,
            Schema = _trinoSchema
        };

        _logger.LogInformation("Ejecutando consulta en Trino: {Query}", queryString);

        try
        {
            // Usamos el patrón estándar de ADO.NET
            await using var connection = new TrinoConnection(properties);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = queryString;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var values = new object[reader.FieldCount];
                reader.GetValues(values);

                try
                {
                    results.Add(rowParser(values));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al parsear una fila del resultado de Trino. Fila: {RowData}", string.Join(",", values));
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar la consulta en Trino.");
            throw; // Relanzar la excepción para que el controlador la maneje
        }

        return results;
    }
}
