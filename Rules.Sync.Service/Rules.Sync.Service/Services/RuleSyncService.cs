using System.Text.Json;
using Rules.Sync.Service.Models;
using StackExchange.Redis;

namespace Rules.Sync.Service.Services
{
    /// <summary>
    /// Servicio encargado de sincronizar la definición de reglas en Redis.
    /// </summary>
    public class RuleSyncService
    {
        private readonly ILogger<RuleSyncService> _logger;
        private readonly IDatabase _redisDb;

        public RuleSyncService(ILogger<RuleSyncService> logger, IConnectionMultiplexer redis)
        {
            _logger = logger;
            _redisDb = redis.GetDatabase();
        }

        /// <summary>
        /// Crea o actualiza una regla en Redis. Si la regla está inactiva, se elimina.
        /// </summary>
        /// <param name="rule">Regla a sincronizar.</param>
        public async Task SyncRuleAsync(RuleDefinition rule)
        {
            if (!rule.IsActive)
            {
                _logger.LogInformation(
                    "Regla ID: {RuleId} está inactiva. Se procederá a eliminarla de Redis.",
                    rule.RuleId
                );
                await DeleteRuleAsync(rule);
                return;
            }

            var redisHashKey = $"rules:{rule.VehiculoId}";
            var ruleJson = JsonSerializer.Serialize(rule);

            try
            {
                await _redisDb.HashSetAsync(redisHashKey, rule.RuleId, ruleJson);
                _logger.LogInformation(
                    "Regla ID: {RuleId} sincronizada en Redis. Hash: {Key}, Payload: {Payload}",
                    rule.RuleId,
                    redisHashKey,
                    ruleJson
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, 
                    "Error al sincronizar la Regla ID: {RuleId} en Redis. Hash: {Key}", 
                    rule.RuleId, 
                    redisHashKey
                );
                throw;
            }
        }

        /// <summary>
        /// Elimina una regla específica de Redis.
        /// </summary>
        /// <param name="rule">Regla a eliminar.</param>
        public async Task DeleteRuleAsync(RuleDefinition rule)
        {
            var redisHashKey = $"rules:{rule.VehiculoId}";

            try
            {
                if (await _redisDb.HashDeleteAsync(redisHashKey, rule.RuleId))
                {
                    _logger.LogInformation(
                        "Regla ID: {RuleId} eliminada del Hash de Redis: {Key}.",
                        rule.RuleId,
                        redisHashKey
                    );
                }
                else
                {
                    _logger.LogWarning(
                        "Intento de eliminar Regla ID: {RuleId} fallido. No se encontró en Redis. Hash: {Key}.",
                        rule.RuleId,
                        redisHashKey
                    );
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al eliminar la Regla ID: {RuleId} del Hash de Redis: {Key}.",
                    rule.RuleId,
                    redisHashKey
                );
                throw;
            }
        }
    }
}