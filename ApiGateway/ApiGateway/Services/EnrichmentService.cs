using StackExchange.Redis;
using System;
using System.Threading.Tasks;
using System.Text.Json;

namespace ApiGateway.Services
{
    public class EnrichmentService
    {
        private readonly IDatabase _redis;
        private readonly IConnectionMultiplexer _muxer;

        public EnrichmentService(IConnectionMultiplexer muxer)
        {
            _muxer = muxer;
            _redis = muxer.GetDatabase();
        }

        public async Task<int?> GetVehiculoIdAsync(string deviceId)
        {
            var key = $"device-info:{deviceId}";
            Console.WriteLine($"[EnrichmentService] Buscando en Redis la clave: {key}");

            var result = await _redis.StringGetAsync(key);

            if (result.HasValue)
            {
                Console.WriteLine($"[EnrichmentService] Valor en Redis: {result}");

                try
                {
                    var jsonDoc = JsonDocument.Parse(result.ToString());

                    if (jsonDoc.RootElement.TryGetProperty("VehiculoId", out var vehiculoProp) &&
                        vehiculoProp.ValueKind == JsonValueKind.Number)
                    {
                        int vehiculoId = vehiculoProp.GetInt32();
                        Console.WriteLine($"[EnrichmentService] VehiculoId obtenido: {vehiculoId}");
                        return vehiculoId;
                    }
                    else
                    {
                        Console.WriteLine("[EnrichmentService] No se encontró la propiedad VehiculoId en el JSON");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[EnrichmentService] ERROR parseando JSON: {ex}");
                }
            }
            else
            {
                Console.WriteLine("[EnrichmentService] Clave no encontrada en Redis");
            }

            return null;
        }

        public void PrintAllKeys()
        {
            Console.WriteLine("[EnrichmentService] Listando todas las claves en Redis:");

            foreach (var endpoint in _muxer.GetEndPoints())
            {
                var server = _muxer.GetServer(endpoint);
                foreach (var key in server.Keys())
                {
                    var value = _redis.StringGet(key);
                    Console.WriteLine($"[Redis] Key: {key}, Value: {value}");
                }
            }
        }
    }
}
