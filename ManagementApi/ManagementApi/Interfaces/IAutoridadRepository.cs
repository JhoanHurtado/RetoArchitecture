using ManagementApi.Entities;

namespace ManagementApi.Interfaces
{

    public interface IAutoridadRepository
    {
        Task<IEnumerable<Autoridad>> GetAllAsync();
        Task<Autoridad?> GetByIdAsync(int id);
        Task<Autoridad> AddAsync(Autoridad autoridad);
        Task UpdateAsync(Autoridad autoridad);
        Task DeleteAsync(int id);
    }
}