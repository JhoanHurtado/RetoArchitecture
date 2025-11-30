using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class PropietarioService
{
    private readonly IPropietarioRepository _repository;

    public PropietarioService(IPropietarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PropietarioResponseDto>> GetAllAsync()
    {
        var propietarios = await _repository.GetAllAsync();
        return propietarios.Select(p => new PropietarioResponseDto { PropietarioId = p.PropietarioId, Nombre = p.Nombre, Email = p.Email, Telefono = p.Telefono });
    }

    public async Task<PropietarioResponseDto?> GetByIdAsync(int id)
    {
        var p = await _repository.GetByIdAsync(id);
        if (p == null) return null;
        return new PropietarioResponseDto { PropietarioId = p.PropietarioId, Nombre = p.Nombre, Email = p.Email, Telefono = p.Telefono };
    }

    public async Task<PropietarioResponseDto> CreateAsync(CreatePropietarioDto dto)
    {
        var propietario = new Propietario { Nombre = dto.Nombre, Email = dto.Email, Telefono = dto.Telefono };
        var newPropietario = await _repository.AddAsync(propietario);
        return new PropietarioResponseDto { PropietarioId = newPropietario.PropietarioId, Nombre = newPropietario.Nombre, Email = newPropietario.Email, Telefono = newPropietario.Telefono };
    }

    public async Task<bool> UpdateAsync(int id, UpdatePropietarioDto dto)
    {
        var propietario = await _repository.GetByIdAsync(id);
        if (propietario == null) return false;

        propietario.Nombre = dto.Nombre;
        propietario.Email = dto.Email;
        propietario.Telefono = dto.Telefono;

        await _repository.UpdateAsync(propietario);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var propietario = await _repository.GetByIdAsync(id);
        if (propietario == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
