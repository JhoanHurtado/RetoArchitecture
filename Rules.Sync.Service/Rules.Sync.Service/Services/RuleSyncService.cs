using System.Text;
using System.Text.Json;
using Rules.Sync.Service.Models;
using StackExchange.Redis;

namespace Rules.Sync.Service.Services
{
    // Servicio que se encarga de enviar la definición de la regla al Stream Processor.
    public class RuleSyncService
    {
        private readonly ILogger<RuleSyncService> _logger;
        private readonly IDatabase _redisDb;

        // HttpClient se inyecta y ya tiene la BaseAddress configurada (URL del Stream Processor).
        public RuleSyncService(ILogger<RuleSyncService> logger, IConnectionMultiplexer redis)
        {
            _logger = logger;
            _redisDb = redis.GetDatabase();
        }

        /// <summary>
        /// Crea o actualiza una regla en la caché de Redis.
        /// Si la regla se marca como inactiva, se elimina de la caché.
        /// </summary>
        public async Task SyncRuleAsync(RuleDefinition rule)
        {
            // Si la regla está inactiva, la tratamos como una eliminación.
            if (!rule.IsActive)
            {
                _logger.LogInformation("Regla ID: {RuleId} está inactiva. Eliminándola de la caché.", rule.RuleId);
                await DeleteRuleAsync(rule);
                return;
            }

            _logger.LogInformation("Sincronizando Regla ID: {RuleId}, Versión: {Version}", rule.RuleId, rule.Version);
            var ruleJson = JsonSerializer.Serialize(rule);
            // Usamos un Hash de Redis para agrupar todas las reglas de un vehículo.
            var redisHashKey = $"rules:{rule.VehiculoId}";

            try
            {
                await _redisDb.HashSetAsync(redisHashKey, rule.RuleId, ruleJson);
                _logger.LogInformation("Regla ID: {RuleId} guardada en el Hash de Redis: {Key}", rule.RuleId, redisHashKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR al guardar la Regla ID: {RuleId} en Redis.", rule.RuleId);
                throw;
            }
        }

        /// <summary>
        /// Elimina una regla de la caché de Redis.
        /// </summary>
        public async Task DeleteRuleAsync(RuleDefinition rule)
        {
            // Eliminamos el campo específico del Hash.
            var redisHashKey = $"rules:{rule.VehiculoId}";
            if (await _redisDb.HashDeleteAsync(redisHashKey, rule.RuleId))
            {
                _logger.LogInformation("Regla ID: {RuleId} eliminada del Hash de Redis: {Key}.", rule.RuleId, redisHashKey);
            }
        }
    }
}