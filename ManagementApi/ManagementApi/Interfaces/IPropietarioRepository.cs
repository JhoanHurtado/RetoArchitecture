using ManagementApi.Entities;

namespace ManagementApi.Interfaces;

public interface IPropietarioRepository
{
    Task<IEnumerable<Propietario>> GetAllAsync();
    Task<Propietario?> GetByIdAsync(int id);
    Task<Propietario> AddAsync(Propietario propietario);
    Task UpdateAsync(Propietario propietario);
    Task DeleteAsync(int id);
}
