using System.Text.Json;
using ApiGateway.Json;
using ApiGateway.Models;
using Confluent.Kafka;

namespace ApiGateway.Services
{
    public class EventBusService
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _topic;

        public EventBusService(IProducer<string, string> producer, IConfiguration config)
        {
            _producer = producer;

            _topic = config["KAFKA_TOPIC_RAW_TELEMETRY"] ?? "RAW_TELEMETRY";

            Console.WriteLine($"[EventBusService] Inicializado con tópico: {_topic}");
        }

        public async Task PublishAsync(SignalEnriched signal)
        {
            try
            {
                Console.WriteLine($"[EventBusService] Publicando mensaje para VehiculoId: {signal.VehiculoId}");

                var key = signal.VehiculoId.ToString(); // Particionar por Vehículo

                var value = JsonSerializer.Serialize(signal, AppJsonContext.Default.SignalEnriched);

                Console.WriteLine($"[EventBusService] Mensaje serializado: {value}");

                // Publicar mensaje en Kafka
                var deliveryResult = await _producer.ProduceAsync(_topic, new Message<string, string>
                {
                    Key = key,
                    Value = value
                });

                Console.WriteLine($"[EventBusService] Mensaje publicado en Kafka. Offset: {deliveryResult.Offset}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EventBusService] ERROR al publicar mensaje: {ex}");
                throw; 
            }
        }
    }
}