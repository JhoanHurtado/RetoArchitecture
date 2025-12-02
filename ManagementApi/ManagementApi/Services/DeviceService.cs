using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class DeviceService
{
    private readonly IDeviceRepository _deviceRepository;
    private readonly IVehiculoRepository _vehiculoRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DeviceService> _logger;

    public DeviceService(
        IDeviceRepository deviceRepository, 
        IVehiculoRepository vehiculoRepository, 
        IEventPublisher eventPublisher, 
        IConfiguration configuration, 
        ILogger<DeviceService> logger)
    {
        _deviceRepository = deviceRepository;
        _vehiculoRepository = vehiculoRepository;
        _eventPublisher = eventPublisher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<IEnumerable<DeviceResponseDto>> GetAllDevicesAsync()
    {
        var devices = await _deviceRepository.GetAllAsync();
        return devices.Select(d => new DeviceResponseDto { DeviceId = d.DeviceId, TipoDispositivo = d.TipoDispositivo, VehiculoId = d.VehiculoId, Activo = d.Activo });
    }

    public async Task<DeviceResponseDto?> GetDeviceByIdAsync(string id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);
        if (device == null) return null;
        return new DeviceResponseDto { DeviceId = device.DeviceId, TipoDispositivo = device.TipoDispositivo, VehiculoId = device.VehiculoId, Activo = device.Activo };
    }

    public async Task<DeviceResponseDto> CreateDeviceAsync(CreateDeviceDto createDto)
    {
        var device = new Device
        {
            DeviceId = createDto.DeviceId,
            TipoDispositivo = createDto.TipoDispositivo,
            VehiculoId = createDto.VehiculoId,
            Activo = true,
            FechaInstalacion = DateTime.UtcNow
        };

        var createdDevice = await _deviceRepository.AddAsync(device);

        // Publicar evento en Kafka
        await PublishDeviceEvent("c", createdDevice.DeviceId, createdDevice.Activo, createdDevice.VehiculoId);

        return new DeviceResponseDto { DeviceId = createdDevice.DeviceId, TipoDispositivo = createdDevice.TipoDispositivo, VehiculoId = createdDevice.VehiculoId, Activo = createdDevice.Activo };
    }

    public async Task<DeviceResponseDto?> UpdateDeviceAsync(string id, UpdateDeviceDto updateDto)
    {
        var device = await _deviceRepository.GetByIdAsync(id);
        if (device == null) return null;

        device.TipoDispositivo = updateDto.TipoDispositivo;
        device.VehiculoId = updateDto.VehiculoId;

        await _deviceRepository.UpdateAsync(device);

        // Publicar evento en Kafka
        await PublishDeviceEvent("u", device.DeviceId, device.Activo, device.VehiculoId);

        return new DeviceResponseDto { DeviceId = device.DeviceId, TipoDispositivo = device.TipoDispositivo, VehiculoId = device.VehiculoId, Activo = device.Activo };
    }

    public async Task<bool> DeleteDeviceAsync(string id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);
        if (device == null) return false;

        await _deviceRepository.DeleteAsync(id);
        
        // Publicar evento de eliminación en Kafka
        var deviceTopic = _configuration["KAFKA_TOPIC_DEVICE_EVENTS"];
        var payload = new { DeviceId = id };
        await _eventPublisher.PublishAsync(deviceTopic, "d", payload);

        return true;
    }

    private async Task PublishDeviceEvent(string operation, string deviceId, bool activo, int? vehiculoId)
    {
        try
        {
            var deviceTopic = _configuration["KAFKA_TOPIC_DEVICE_EVENTS"] 
                              ?? throw new InvalidOperationException("El tópico de Kafka 'DeviceEvents' no está configurado.");

            string? placa = null;
            if (vehiculoId.HasValue)
            {
                var vehiculo = await _vehiculoRepository.GetByIdAsync(vehiculoId.Value);
                placa = vehiculo?.Placa;
            }

            var payload = new
            {
                DeviceId = deviceId,
                IsActive = activo, 
                VehiculoId = vehiculoId,
                Placa = placa
            };

            _logger.LogInformation("🚀 Publicando evento de dispositivo en Kafka. Tópico: {Topic}, Operación: {Operation}, DeviceId: {DeviceId}", deviceTopic, operation, deviceId);
            await _eventPublisher.PublishAsync(deviceTopic, operation, payload);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al intentar publicar el evento del dispositivo {DeviceId} en Kafka.", deviceId);
            // No relanzar la excepción para no fallar la operación HTTP principal.
        }
    }
}