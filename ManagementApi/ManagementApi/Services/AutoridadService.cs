using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class AutoridadService
{
    private readonly IAutoridadRepository _repository;

    public AutoridadService(IAutoridadRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AutoridadResponseDto>> GetAllAsync()
    {
        var autoridades = await _repository.GetAllAsync();
        return autoridades.Select(a => new AutoridadResponseDto { AutoridadId = a.AutoridadId, Nombre = a.Nombre, Tipo = a.Tipo, ContactoPrincipal = a.ContactoPrincipal });
    }

    public async Task<AutoridadResponseDto?> GetByIdAsync(int id)
    {
        var autoridad = await _repository.GetByIdAsync(id);
        if (autoridad == null) return null;
        return new AutoridadResponseDto { AutoridadId = autoridad.AutoridadId, Nombre = autoridad.Nombre, Tipo = autoridad.Tipo, ContactoPrincipal = autoridad.ContactoPrincipal };
    }

    public async Task<AutoridadResponseDto> CreateAsync(CreateAutoridadDto dto)
    {
        var autoridad = new Autoridad
        {
            Nombre = dto.Nombre,
            Tipo = dto.Tipo,
            ContactoPrincipal = dto.ContactoPrincipal
        };
        var newAutoridad = await _repository.AddAsync(autoridad);
        return new AutoridadResponseDto { AutoridadId = newAutoridad.AutoridadId, Nombre = newAutoridad.Nombre, Tipo = newAutoridad.Tipo, ContactoPrincipal = newAutoridad.ContactoPrincipal };
    }

    public async Task<bool> UpdateAsync(int id, UpdateAutoridadDto dto)
    {
        var autoridad = await _repository.GetByIdAsync(id);
        if (autoridad == null) return false;

        autoridad.Nombre = dto.Nombre;
        autoridad.Tipo = dto.Tipo;
        autoridad.ContactoPrincipal = dto.ContactoPrincipal;

        await _repository.UpdateAsync(autoridad);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var autoridad = await _repository.GetByIdAsync(id);
        if (autoridad == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}