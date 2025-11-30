using System.Text.Json;
using Rules.Sync.Service.Models;
using StackExchange.Redis;

namespace Rules.Sync.Service.Services;

public class VehicleSyncService
{
    private readonly ILogger<VehicleSyncService> _logger;
    private readonly IDatabase _redisDb;

    public VehicleSyncService(ILogger<VehicleSyncService> logger, IConnectionMultiplexer redis)
    {
        _logger = logger;
        _redisDb = redis.GetDatabase();
    }

    public async Task SyncVehicleAsync(VehicleInfo vehicle)
    {
        if (string.IsNullOrEmpty(vehicle.DeviceId))
        {
            _logger.LogWarning("Vehículo con ID {VehicleId} no tiene un DeviceId asociado. No se puede sincronizar.", vehicle.VehiculoId);
            return;
        }

        // La clave en Redis será el DeviceId, para que el ApiGateway pueda buscarlo directamente.
        var redisKey = $"device:{vehicle.DeviceId}";
        var vehicleJson = JsonSerializer.Serialize(vehicle);

        await _redisDb.StringSetAsync(redisKey, vehicleJson);
        _logger.LogInformation("Vehículo ID {VehicleId} (Device: {DeviceId}) sincronizado en Redis con clave: {Key}", 
            vehicle.VehiculoId, vehicle.DeviceId, redisKey);
    }

    /// <summary>
    /// Elimina un vehículo de la caché de Redis.
    /// </summary>
    public async Task DeleteVehicleAsync(VehicleInfo vehicle)
    {
        var redisKey = $"device:{vehicle.DeviceId}";
        if (await _redisDb.KeyDeleteAsync(redisKey))
        {
            _logger.LogInformation("Vehículo ID {VehicleId} (Device: {DeviceId}) eliminado de Redis (clave: {Key}).", vehicle.VehiculoId, vehicle.DeviceId, redisKey);
        }
    }
}
