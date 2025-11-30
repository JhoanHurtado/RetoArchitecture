using Confluent.Kafka;
using System.Text.Json;
using ManagementApi.Models;

namespace ManagementApi.Services;

public class KafkaEventPublisher : IEventPublisher
{
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<KafkaEventPublisher> _logger;

    public KafkaEventPublisher(IConfiguration configuration, ILogger<KafkaEventPublisher> logger)
    {
        var producerConfig = new ProducerConfig();
        configuration.GetSection("Kafka:ProducerSettings").Bind(producerConfig);
        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        _logger = logger;
    }

    public async Task PublishAsync<T>(string topic, string operation, T payload)
    {
        var changeEvent = new ChangeEvent<T>
        {
            Operation = operation,
            Payload = payload
        };

        var message = JsonSerializer.Serialize(changeEvent);

        try
        {
            var deliveryResult = await _producer.ProduceAsync(topic, new Message<Null, string> { Value = message });
            _logger.LogInformation("Evento publicado en {Topic} (Partición: {Partition}, Offset: {Offset}): {Message}", topic, deliveryResult.Partition, deliveryResult.Offset, message);
        }
        catch (ProduceException<Null, string> e)
        {
            _logger.LogError(e, "Error al publicar evento en Kafka para el tópico {Topic}", topic);
            throw;
        }
    }
}