using StackExchange.Redis;

namespace ApiGateway.Services
{
    public class EnrichmentService
    {
        private readonly IDatabase _redis;

        public EnrichmentService(IConnectionMultiplexer muxer)
        {
            _redis = muxer.GetDatabase();
        }

        public async Task<int?> GetVehiculoIdAsync(string deviceId)
        {
            // Clave optimizada: "map:dev:{deviceId}"
            var key = $"map:dev:{deviceId}";
            var result = await _redis.StringGetAsync(key);

            if (result.HasValue && int.TryParse(result.ToString(), out int vehiculoId))
            {
                return vehiculoId;
            }

            return null; // Dispositivo no registrado o no activo
        }
    }
}