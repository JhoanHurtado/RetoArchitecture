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

        using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig).Build();
        consumer.Subscribe(_topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = consumer.Consume(stoppingToken);
                var changeEvent = JsonSerializer.Deserialize<ChangeEvent<VehicleInfo>>(consumeResult.Message.Value);

                if (changeEvent?.Payload != null)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var vehicleSyncService = scope.ServiceProvider.GetRequiredService<VehicleSyncService>();
                    
                    switch (changeEvent.Operation)
                    {
                        case "c": // Create
                        case "u": // Update
                            await vehicleSyncService.SyncVehicleAsync(changeEvent.Payload);
                            break;
                        case "d": // Delete
                            await vehicleSyncService.DeleteVehicleAsync(changeEvent.Payload);
                            break;
                        default:
                            _logger.LogWarning("Operación desconocida '{Op}' para el vehículo ID: {VehicleId}", 
                                changeEvent.Operation, 
                                changeEvent.Payload.VehiculoId);
                            break;
                    }
                }
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { _logger.LogError(ex, "Error procesando evento de vehículo."); }
        }
        _logger.LogInformation("Vehicle Sync Worker detenido.");
    }
}
