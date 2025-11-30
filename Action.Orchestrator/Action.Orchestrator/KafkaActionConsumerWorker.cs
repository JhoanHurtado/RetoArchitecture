using System.Text.Json;
using Action.Orchestrator.Models;
using Action.Orchestrator.Services;
using Confluent.Kafka;

namespace Action.Orchestrator
{
    // Clase principal del Worker Service que se encarga de consumir el tópico de acciones.
    public class KafkaActionConsumerWorker : BackgroundService
    {
        private readonly ILogger<KafkaActionConsumerWorker> _logger;
        private readonly ActionOrchestratorService _orchestratorService;
        private readonly ConsumerConfig _consumerConfig;
        private readonly string _topic;

        public KafkaActionConsumerWorker(
            ILogger<KafkaActionConsumerWorker> logger, 
            ActionOrchestratorService orchestratorService,
            ConsumerConfig consumerConfig,
            IConfiguration configuration)
        {
            _logger = logger;
            _orchestratorService = orchestratorService;
            _consumerConfig = consumerConfig;
            // Lee el nombre del tópico desde la configuración (appsettings.json o variables de entorno)
            _topic = configuration.GetValue<string>("Kafka:Topic") ?? "ACTION_COMMANDS";
        }

        // Implementación del método que se ejecuta en segundo plano.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Action Consumer Worker iniciado. Escuchando tópico: {Topic}", _topic);

            // Se crea el consumidor de Kafka
            using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig)
                .SetErrorHandler((_, e) => _logger.LogError("Error de Kafka: {Reason}", e.Reason))
                .Build();

            try
            {
                consumer.Subscribe(_topic);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        // Espera por un mensaje (timeout para permitir la cancelación)
                        var consumeResult = consumer.Consume(TimeSpan.FromSeconds(1));

                        if (consumeResult != null)
                        {
                            var jsonMessage = consumeResult.Message.Value;
                            var command = JsonSerializer.Deserialize<ActionCommand>(jsonMessage);

                            if (command != null)
                            {
                                _logger.LogInformation("Comando consumido exitosamente. De: {Offset}", consumeResult.Offset);
                                // Delegar el comando para su orquestación al servicio de negocio
                                await _orchestratorService.ExecuteActionAsync(command);
                            }
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Error al consumir en el tópico {Topic}: {Reason}", _topic, ex.Error.Reason);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error desconocido durante el procesamiento del mensaje.");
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
                _logger.LogInformation("Action Consumer Worker detenido.");
            }
        }
    }
}