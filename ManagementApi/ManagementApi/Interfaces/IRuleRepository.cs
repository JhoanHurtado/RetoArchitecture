using ManagementApi.Entities;

namespace ManagementApi.Interfaces;

public interface IRuleRepository
{
    Task<Regla?> GetByIdAsync(int ruleId);
    Task<Regla> AddAsync(Regla regla);
    Task UpdateAsync(Regla regla);
    Task DeleteAsync(int ruleId);
}
