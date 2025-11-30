using System.Text.Json;
using Confluent.Kafka;
using ManagementApi.DTOs;
using ManagementApi.Interfaces;

namespace ManagementApi.Producers
{
    public class RuleProducer : IRuleProducer
    {
        private readonly IProducer<Null, string> _producer;
        private readonly string _topic;
        private readonly ILogger<RuleProducer> _logger;

        public RuleProducer(IProducer<Null, string> producer, IConfiguration configuration, ILogger<RuleProducer> logger)
        {
            _producer = producer;
            _topic = configuration["Kafka:RuleManagementTopic"];
            _logger = logger;
        }

        public async Task ProduceRuleChangeAsync(string operation, RuleDto rule)
        {
            var changeEvent = new
            {
                op = operation,
                payload = rule
            };

            var message = JsonSerializer.Serialize(changeEvent);

            try
            {
                var deliveryResult = await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = message });
                _logger.LogInformation("Evento de regla '{RuleId}' enviado al tópico '{Topic}' en la partición {Partition} con offset {Offset}",
                    rule.RuleId, deliveryResult.Topic, deliveryResult.Partition, deliveryResult.Offset);
            }
            catch (ProduceException<Null, string> e)
            {
                _logger.LogError(e, "Error al producir mensaje de regla en Kafka: {Reason}", e.Error.Reason);
                throw;
            }
        }
    }

}