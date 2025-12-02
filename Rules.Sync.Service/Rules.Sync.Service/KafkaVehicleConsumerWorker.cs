using System.Text.Json;
using Confluent.Kafka;
using Rules.Sync.Service.Models;
using Rules.Sync.Service.Services;

namespace Rules.Sync.Service;

public class KafkaVehicleConsumerWorker : BackgroundService
{
    private readonly ILogger<KafkaVehicleConsumerWorker> _logger;
    private readonly ConsumerConfig _consumerConfig;
    private readonly IServiceProvider _serviceProvider;
    private readonly string _topic;

    public KafkaVehicleConsumerWorker(
        ILogger<KafkaVehicleConsumerWorker> logger,
        ConsumerConfig consumerConfig,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _consumerConfig = consumerConfig;
        _serviceProvider = serviceProvider;
        _topic = configuration.GetValue<string>("Kafka:VehicleTopic") ?? "VEHICLE_EVENTS_TOPIC";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Vehicle Sync Worker iniciado. Escuchando tópico: {Topic}", _topic);

        using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka error: {Reason}", e.Reason))
            .Build();
        consumer.Subscribe(_topic);

        _logger.LogInformation("Subscripción completada al tópico: {Topic}", _topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogDebug("Esperando mensaje de Kafka...");
                var consumeResult = consumer.Consume(stoppingToken);

                if (consumeResult == null)
                {
                    _logger.LogWarning("Se recibió un mensaje nulo.");
                    continue;
                }

                _logger.LogInformation("Mensaje recibido en offset {Offset}: {Message}", 
                    consumeResult.Offset, consumeResult.Message.Value);

                ChangeEvent<VehicleInfo>? changeEvent = null;

                try
                {
                    changeEvent = JsonSerializer.Deserialize<ChangeEvent<VehicleInfo>>(consumeResult.Message.Value);
                    if (changeEvent == null)
                    {
                        _logger.LogWarning("Mensaje recibido no pudo ser deserializado correctamente.");
                        continue;
                    }
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error deserializando mensaje: {Message}", consumeResult.Message.Value);
                    continue;
                }

                using var scope = _serviceProvider.CreateScope();
                var vehicleSyncService = scope.ServiceProvider.GetRequiredService<VehicleSyncService>();

                _logger.LogInformation("Procesando operación '{Op}' para vehículo ID: {VehicleId}", 
                    changeEvent.Operation, 
                    changeEvent.Payload?.VehiculoId);

                switch (changeEvent.Operation)
                {
                    case "c": // Create
                    case "u": // Update
                        await vehicleSyncService.SyncVehicleAsync(changeEvent.Payload!);
                        _logger.LogInformation("Vehículo ID {VehicleId} sincronizado correctamente.", changeEvent.Payload!.VehiculoId);
                        break;

                    case "d": // Delete
                        await vehicleSyncService.DeleteVehicleAsync(changeEvent.Payload!);
                        _logger.LogInformation("Vehículo ID {VehicleId} eliminado correctamente.", changeEvent.Payload!.VehiculoId);
                        break;

                    default:
                        _logger.LogWarning("Operación desconocida '{Op}' para el vehículo ID: {VehicleId}", 
                            changeEvent.Operation, 
                            changeEvent.Payload?.VehiculoId);
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Operación cancelada, cerrando consumidor Kafka.");
                break;
            }
            catch (ConsumeException cex)
            {
                _logger.LogError(cex, "Error consumiendo mensaje de Kafka: {Reason}", cex.Error.Reason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado procesando evento de vehículo.");
            }
        }

        _logger.LogInformation("Vehicle Sync Worker detenido.");
    }
}