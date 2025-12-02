using System.Text.Json;
using Rules.Sync.Service.Models;
using StackExchange.Redis;

namespace Rules.Sync.Service.Services;

/// <summary>
/// Servicio encargado de sincronizar la información de vehículos en Redis.
/// </summary>
public class VehicleSyncService
{
    private readonly ILogger<VehicleSyncService> _logger;
    private readonly IDatabase _redisDb;

    public VehicleSyncService(ILogger<VehicleSyncService> logger, IConnectionMultiplexer redis)
    {
        _logger = logger;
        _redisDb = redis.GetDatabase();
    }

    /// <summary>
    /// Sincroniza o actualiza la información de un vehículo en Redis.
    /// </summary>
    /// <param name="vehicle">Información del vehículo a sincronizar.</param>
    public async Task SyncVehicleAsync(VehicleInfo vehicle)
    {
        if (vehicle.VehiculoId == 0 && string.IsNullOrEmpty(vehicle.Placa))
        {
            _logger.LogWarning(
                "Vehículo inválido: no tiene VehiculoId ni Placa. Payload: {Payload}",
                JsonSerializer.Serialize(vehicle)
            );
            return;
        }

        // Guardamos por VehiculoId y por Placa
        var redisKeyById = $"vehiculo:id:{vehicle.VehiculoId}";
        var redisKeyByPlaca = $"vehiculo:placa:{vehicle.Placa}";
        var vehicleJson = JsonSerializer.Serialize(vehicle);

        await _redisDb.StringSetAsync(redisKeyById, vehicleJson);
        await _redisDb.StringSetAsync(redisKeyByPlaca, vehicleJson);

        _logger.LogInformation(
            "Vehículo ID {VehicleId}, Placa {Placa} sincronizado en Redis. Claves: {KeyById}, {KeyByPlaca}. Payload: {Payload}",
            vehicle.VehiculoId,
            vehicle.Placa,
            redisKeyById,
            redisKeyByPlaca,
            vehicleJson
        );
    }

    /// <summary>
    /// Elimina un vehículo de Redis.
    /// </summary>
    /// <param name="vehicle">Información del vehículo a eliminar.</param>
    public async Task DeleteVehicleAsync(VehicleInfo vehicle)
    {
        var redisKeyById = $"vehiculo:id:{vehicle.VehiculoId}";
        var redisKeyByPlaca = $"vehiculo:placa:{vehicle.Placa}";

        var deletedById = await _redisDb.KeyDeleteAsync(redisKeyById);
        var deletedByPlaca = await _redisDb.KeyDeleteAsync(redisKeyByPlaca);

        if (deletedById || deletedByPlaca)
        {
            _logger.LogInformation(
                "Vehículo ID {VehicleId}, Placa {Placa} eliminado de Redis. Claves: {KeyById}, {KeyByPlaca}.",
                vehicle.VehiculoId,
                vehicle.Placa,
                redisKeyById,
                redisKeyByPlaca
            );
        }
        else
        {
            _logger.LogWarning(
                "Intento de eliminar vehículo ID {VehicleId}, Placa {Placa} fallido. Claves no encontradas en Redis: {KeyById}, {KeyByPlaca}.",
                vehicle.VehiculoId,
                vehicle.Placa,
                redisKeyById,
                redisKeyByPlaca
            );
        }
    }

    /// <summary>
    /// Consulta un vehículo en Redis por su ID.
    /// </summary>
    public async Task<VehicleInfo?> GetVehicleByIdAsync(int vehiculoId)
    {
        var redisKey = $"vehiculo:id:{vehiculoId}";
        var json = await _redisDb.StringGetAsync(redisKey);
        return json.HasValue ? JsonSerializer.Deserialize<VehicleInfo>(json.ToString()) : null;
    }

    /// <summary>
    /// Consulta un vehículo en Redis por su Placa.
    /// </summary>
    public async Task<VehicleInfo?> GetVehicleByPlacaAsync(string placa)
    {
        var redisKey = $"vehiculo:placa:{placa}";
        var json = await _redisDb.StringGetAsync(redisKey);
        return json.HasValue ? JsonSerializer.Deserialize<VehicleInfo>(json.ToString()) : null;
    }
}