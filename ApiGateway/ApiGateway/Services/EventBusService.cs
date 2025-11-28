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
            _topic = config["Kafka:Topic"] ?? "senales-input";
        }

        public async Task PublishAsync(SignalEnriched signal)
        {
            var key = signal.VehiculoId.ToString(); // Particionar por Vehículo

            // Serializamos usando el contexto generado para mejor rendimiento
            // AOT-safe y con tipado fuerte mejora velocidad y reduce errores
            var value = JsonSerializer.Serialize(signal, AppJsonContext.Default.SignalEnriched);

            await _producer.ProduceAsync(_topic, new Message<string, string>
            {
                Key = key,
                Value = value
            });
        }
    }
}