using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Confluent.Kafka;
using Rules.Sync.Service.Models;
using Rules.Sync.Service.Services;

namespace Rules.Sync.Service
{
    // Servicio de fondo que consume continuamente el tópico de definición de reglas.
    public class KafkaRuleConsumerWorker : BackgroundService
    {
        private readonly ILogger<KafkaRuleConsumerWorker> _logger;
        private readonly ConsumerConfig _consumerConfig;
        private readonly IServiceProvider _serviceProvider;
        private readonly string _topic;

        public KafkaRuleConsumerWorker(
            ILogger<KafkaRuleConsumerWorker> logger, 
            ConsumerConfig consumerConfig,
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            _logger = logger;
            _consumerConfig = consumerConfig;
            _serviceProvider = serviceProvider;
            _topic = configuration.GetValue<string>("Kafka:RuleTopic") ?? "RULE_MANAGEMENT_TOPIC";
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Rule Sync Service iniciado. Escuchando tópico: {Topic}", _topic);

            using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig)
                .SetErrorHandler((_, e) => _logger.LogError("Error de Kafka: {Reason}", e.Reason))
                .Build();

            try
            {
                consumer.Subscribe(_topic);

                while (!stoppingToken.IsCancellationRequested)
                {
                    var consumeResult = consumer.Consume(TimeSpan.FromSeconds(1));

                    if (consumeResult != null)
                    {
                        var jsonMessage = consumeResult.Message.Value;
                        try
                        {
                            var changeEvent = JsonSerializer.Deserialize<ChangeEvent<RuleDefinition>>(jsonMessage);
                            if (changeEvent?.Payload != null)
                            {
                                using (var scope = _serviceProvider.CreateScope())
                                {
                                    var ruleSyncService = scope.ServiceProvider.GetRequiredService<RuleSyncService>();
                                    
                                    switch (changeEvent.Operation)
                                    {
                                        case "c": // Create
                                        case "u": // Update
                                            await ruleSyncService.SyncRuleAsync(changeEvent.Payload);
                                            break;
                                        case "d": // Delete
                                            await ruleSyncService.DeleteRuleAsync(changeEvent.Payload);
                                            break;
                                        default:
                                            _logger.LogWarning("Operación desconocida '{Op}' para la regla ID: {RuleId}", 
                                                changeEvent.Operation, 
                                                changeEvent.Payload.RuleId);
                                            break;
                                    }
                                }
                            }
                        }
                        catch (JsonException ex)
                        {
                            _logger.LogError(ex, "Error de deserialización para la regla: {Value}", jsonMessage);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error desconocido durante la sincronización de la regla.");
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // El servicio ha sido detenido.
            }
            finally
            {
                consumer.Close();
                _logger.LogInformation("Rule Sync Service detenido.");
            }
        }
    }
}