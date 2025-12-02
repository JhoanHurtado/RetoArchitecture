using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class VehiculoService
{
    private readonly IVehiculoRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<VehiculoService> _logger;

    public VehiculoService(IVehiculoRepository repository, IEventPublisher eventPublisher, IConfiguration configuration, ILogger<VehiculoService> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<IEnumerable<VehiculoResponseDto>> GetAllAsync()
    {
        var vehiculos = await _repository.GetAllAsync();
        return vehiculos.Select(v => new VehiculoResponseDto { VehiculoId = v.VehiculoId, Placa = v.Placa, PropietarioId = v.PropietarioId, Tipo = v.Tipo, UltimoEstado = v.UltimoEstado });
    }

    public async Task<VehiculoResponseDto?> GetByIdAsync(int id)
    {
        var v = await _repository.GetByIdAsync(id);
        if (v == null) return null;
        return new VehiculoResponseDto { VehiculoId = v.VehiculoId, Placa = v.Placa, PropietarioId = v.PropietarioId, Tipo = v.Tipo, UltimoEstado = v.UltimoEstado };
    }

    public async Task<VehiculoResponseDto> CreateAsync(CreateVehiculoDto dto)
    {
        var vehiculo = new Vehiculo
        {
            Placa = dto.Placa,
            Tipo = dto.Tipo,
            PropietarioId = dto.PropietarioId,
            UltimoEstado = "{}"
        };
        var newVehiculo = await _repository.AddAsync(vehiculo);

        // Publicar evento de creación en Kafka
        await PublishVehicleEvent("c", newVehiculo);

        return new VehiculoResponseDto { VehiculoId = newVehiculo.VehiculoId, Placa = newVehiculo.Placa, PropietarioId = newVehiculo.PropietarioId, Tipo = newVehiculo.Tipo, UltimoEstado = newVehiculo.UltimoEstado };
    }

    public async Task<bool> UpdateAsync(int id, UpdateVehiculoDto dto)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null) return false;

        vehiculo.Placa = dto.Placa;
        vehiculo.Tipo = dto.Tipo;
        vehiculo.PropietarioId = dto.PropietarioId;

        await _repository.UpdateAsync(vehiculo);

        // Publicar evento de actualización en Kafka
        await PublishVehicleEvent("u", vehiculo);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null) return false;

        await _repository.DeleteAsync(id);

        // Publicar evento de eliminación en Kafka
        await PublishVehicleEvent("d", vehiculo);

        return true;
    }

    /// <summary>
    /// Publica un evento de cambio de vehículo en el tópico de Kafka correspondiente.
    /// </summary>
    private async Task PublishVehicleEvent(string operation, Vehiculo vehiculo)
    {
        try
        {
            var vehicleTopic = _configuration["KAFKA_TOPIC_VEHICLE_EVENTS"]
                              ?? throw new InvalidOperationException("El tópico de Kafka 'KAFKA_TOPIC_VEHICLE_EVENTS' no está configurado.");

            var payload = new
            {
                VehiculoId = vehiculo.VehiculoId,
                Placa = vehiculo.Placa,
                OwnerId = vehiculo.PropietarioId 
            };

            _logger.LogInformation("🚀 Publicando evento de vehículo en Kafka. Tópico: {Topic}, Operación: {Operation}, VehiculoId: {VehiculoId}", vehicleTopic, operation, vehiculo.VehiculoId);
            await _eventPublisher.PublishAsync(vehicleTopic, operation, payload);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al intentar publicar el evento del vehículo {VehiculoId} en Kafka.", vehiculo.VehiculoId);
        }
    }
}
