using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class VehiculoService
{
    private readonly IVehiculoRepository _repository;

    public VehiculoService(IVehiculoRepository repository)
    {
        _repository = repository;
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
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
