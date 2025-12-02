using Confluent.Kafka;
using StackExchange.Redis;
using System.Text.Json;
using Rules.Sync.Service.Models;

namespace Rules.Sync.Service.Services;

/// <summary>
/// Servicio en segundo plano que consume eventos de dispositivos desde Kafka
/// y sincroniza la información relevante en Redis.
/// </summary>
public class DeviceSyncService : BackgroundService
{
    private readonly ILogger<DeviceSyncService> _logger;
    private readonly IConsumer<Ignore, string> _consumer;
    private readonly IConnectionMultiplexer _redis;
    private readonly string _deviceTopic;

    public DeviceSyncService(IConfiguration configuration, ILogger<DeviceSyncService> logger, IConnectionMultiplexer redis)
    {
        _logger = logger;
        _redis = redis;

        var kafkaConfig = configuration.GetSection("Kafka");
        _deviceTopic = kafkaConfig.GetValue<string>("DeviceTopic") 
                       ?? throw new InvalidOperationException("Kafka:DeviceTopic no está configurado.");

        var consumerConfig = new ConsumerConfig();
        kafkaConfig.GetSection("ConsumerSettings").Bind(consumerConfig);

        _consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_deviceTopic);
        _logger.LogInformation("DeviceSyncService suscrito al tópico '{Topic}'", _deviceTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = await Task.Run(() => _consumer.Consume(stoppingToken), stoppingToken);
                var message = consumeResult.Message.Value;
                _logger.LogInformation("Mensaje Kafka recibido: {Message}", message);

                var changeEvent = JsonSerializer.Deserialize<ChangeEvent<DeviceInfoPayload>>(
                    message,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (changeEvent == null)
                {
                    _logger.LogWarning("No se pudo deserializar el mensaje: {Message}", message);
                    continue;
                }

                if (changeEvent.Payload == null)
                {
                    _logger.LogWarning("Payload nulo en el mensaje: {Message}", message);
                    continue;
                }

                if (string.IsNullOrEmpty(changeEvent.Operation))
                {
                    _logger.LogWarning("Operation nula o vacía en el mensaje: {Message}", message);
                    continue;
                }

                _logger.LogInformation(
                    "Procesando operación '{Op}' para DeviceId: {DeviceId}", 
                    changeEvent.Operation, 
                    changeEvent.Payload.DeviceId
                );

                await ProcessDeviceEvent(changeEvent);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("La operación de consumo de eventos de dispositivo fue cancelada.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando el evento de dispositivo desde Kafka.");
            }
        }
    }

    private async Task ProcessDeviceEvent(ChangeEvent<DeviceInfoPayload> changeEvent)
    {
        var db = _redis.GetDatabase();
        var payload = changeEvent.Payload;
        var redisKey = $"device-info:{payload.DeviceId}";

        switch (changeEvent.Operation.ToLower())
        {
            case "d": // Delete
                await db.KeyDeleteAsync(redisKey);
                _logger.LogInformation("Información del dispositivo '{DeviceId}' eliminada de Redis.", payload.DeviceId);
                break;

            case "c": // Create
            case "u": // Update
                var cacheEntry = JsonSerializer.Serialize(payload);
                await db.StringSetAsync(redisKey, cacheEntry);
                _logger.LogInformation("Información del dispositivo '{DeviceId}' guardada/actualizada en Redis: {Payload}", payload.DeviceId, cacheEntry);
                break;

            default:
                _logger.LogWarning("Operación desconocida '{Op}' para el dispositivo ID: {DeviceId}", changeEvent.Operation, payload.DeviceId);
                break;
        }
    }

    public override void Dispose()
    {
        _consumer.Close();
        _consumer.Dispose();
        base.Dispose();
    }
}