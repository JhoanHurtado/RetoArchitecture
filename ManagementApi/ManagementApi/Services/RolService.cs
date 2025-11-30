using ManagementApi.DTOs;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class RolService
{
    private readonly IRolRepository _repository;

    public RolService(IRolRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RolResponseDto>> GetAllAsync()
    {
        var roles = await _repository.GetAllAsync();
        return roles.Select(r => new RolResponseDto { RolId = r.RolId, NombreRol = r.NombreRol });
    }

    public async Task<RolResponseDto?> GetByIdAsync(int id)
    {
        var rol = await _repository.GetByIdAsync(id);
        if (rol == null) return null;
        return new RolResponseDto { RolId = rol.RolId, NombreRol = rol.NombreRol };
    }
}
