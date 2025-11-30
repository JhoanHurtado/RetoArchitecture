using Amazon;
using Amazon.Athena;
using Amazon.Athena.Model;
using Amazon.Runtime;
using ManagementApi.DTOs.Analytics;
using ManagementApi.Interfaces;

namespace ManagementApi.Repositories;

/// <summary>
/// Implementación del repositorio de analíticas que consulta un Data Lake usando AWS Athena.
/// </summary>
public class DataLakeAnalyticsRepository : IAnalyticsRepository
{
    private readonly IAmazonAthena _athenaClient;
    private readonly string _database;
    private readonly string _s3OutputLocation;
    private readonly ILogger<DataLakeAnalyticsRepository> _logger;

    public DataLakeAnalyticsRepository(IConfiguration configuration, ILogger<DataLakeAnalyticsRepository> logger, IAmazonAthena athenaClient)
    {
        _logger = logger;
        _athenaClient = athenaClient;
        _database = configuration["AWS:AthenaDatabase"]!;
        _s3OutputLocation = configuration["AWS:AthenaS3OutputLocation"]!;
    }

    public async Task<IEnumerable<TelemetryHistoryDto>> GetTelemetryHistoryAsync(string deviceId, long startTime, long endTime, string? interval)
    {
        // Asumimos que la tabla en Athena se llama 'telemetry_raw'
        // y tiene columnas: device_id, timestamp, metric_name, value, unit.
        // ¡IMPORTANTE! Las consultas SQL son sensibles a inyección si no se sanitizan las entradas.
        // En un entorno de producción, valida y sanitiza 'deviceId' y 'interval'.
        var query = $@"
            SELECT timestamp, value, metric_name, unit
            FROM ""{_database}"".""telemetry_raw""
            WHERE device_id = '{deviceId}'
            AND ""timestamp"" BETWEEN {startTime} AND {endTime}
            ORDER BY ""timestamp"" ASC;
        ";

        return await ExecuteQueryAndParseResultsAsync(query, row => new TelemetryHistoryDto
        {
            Timestamp = long.Parse(row.Data[0].VarCharValue),
            Value = double.Parse(row.Data[1].VarCharValue),
            MetricName = row.Data[2].VarCharValue,
            Unit = row.Data[3].VarCharValue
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
            FROM ""{_database}"".""telemetry_raw""
            WHERE device_id = '{deviceId}'
            AND ""timestamp"" BETWEEN {startTime} AND {endTime};
        ";
        
        var results = await ExecuteQueryAndParseResultsAsync(query, row => new TelemetrySummaryDto
        {
            TotalRecords = long.Parse(row.Data[0].VarCharValue),
            AverageValue = double.TryParse(row.Data[1].VarCharValue, out var avg) ? avg : 0.0,
            MinValue = double.TryParse(row.Data[2].VarCharValue, out var min) ? min : 0.0,
            MaxValue = double.TryParse(row.Data[3].VarCharValue, out var max) ? max : 0.0
        });

        // La consulta de agregación siempre devuelve una sola fila.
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

        var query = $@"SELECT anomaly_id, device_id, metric, detected_at, severity, status FROM ""{_database}"".""anomalies"" {whereSql};";

        return await ExecuteQueryAndParseResultsAsync(query, row => new AnomalyDto
        {
            AnomalyId = row.Data[0].VarCharValue,
            DeviceId = row.Data[1].VarCharValue,
            Metric = row.Data[2].VarCharValue,
            DetectedAt = long.Parse(row.Data[3].VarCharValue),
            Severity = row.Data[4].VarCharValue,
            Status = row.Data[5].VarCharValue
        });
    }

    /// <summary>
    /// Método genérico para ejecutar una consulta en Athena y parsear los resultados.
    /// </summary>
    private async Task<IEnumerable<T>> ExecuteQueryAndParseResultsAsync<T>(string queryString, Func<Row, T> rowParser)
    {
        var startQueryRequest = new StartQueryExecutionRequest
        {
            QueryString = queryString,
            QueryExecutionContext = new QueryExecutionContext { Database = _database },
            ResultConfiguration = new ResultConfiguration { OutputLocation = _s3OutputLocation }
        };

        var startQueryResponse = await _athenaClient.StartQueryExecutionAsync(startQueryRequest);
        var queryExecutionId = startQueryResponse.QueryExecutionId;

        var getQueryExecutionRequest = new GetQueryExecutionRequest { QueryExecutionId = queryExecutionId };

        // Sondear el estado de la consulta hasta que termine
        QueryExecutionState? state = null;
        var stopWatch = System.Diagnostics.Stopwatch.StartNew();
        while (stopWatch.Elapsed.TotalMinutes < 2) // Timeout de 2 minutos
        {
            var getQueryExecutionResponse = await _athenaClient.GetQueryExecutionAsync(getQueryExecutionRequest);
            state = getQueryExecutionResponse.QueryExecution.Status.State;

            if (state == QueryExecutionState.SUCCEEDED)
            {
                break;
            }

            if (state == QueryExecutionState.FAILED || state == QueryExecutionState.CANCELLED)
            {
                var reason = getQueryExecutionResponse.QueryExecution.Status.StateChangeReason;
                _logger.LogError("La consulta de Athena falló o fue cancelada. Razón: {Reason}", reason);
                throw new InvalidOperationException($"La consulta de Athena falló: {reason}");
            }

            await Task.Delay(1000); // Esperar 1 segundo antes de volver a sondear
        }

        if (state != QueryExecutionState.SUCCEEDED)
        {
            throw new TimeoutException("La consulta de Athena excedió el tiempo de espera.");
        }

        // Obtener los resultados
        var getQueryResultsRequest = new GetQueryResultsRequest { QueryExecutionId = queryExecutionId };
        var getQueryResultsResponse = await _athenaClient.GetQueryResultsAsync(getQueryResultsRequest);

        var results = new List<T>();
        // La primera fila es la cabecera, la omitimos (Skip(1))
        foreach (var row in getQueryResultsResponse.ResultSet.Rows.Skip(1))
        {
            try
            {
                results.Add(rowParser(row));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al parsear una fila del resultado de Athena. Fila: {RowData}", string.Join(",", row.Data.Select(d => d.VarCharValue)));
                // Continuar con la siguiente fila
            }
        }

        return results;
    }
}
