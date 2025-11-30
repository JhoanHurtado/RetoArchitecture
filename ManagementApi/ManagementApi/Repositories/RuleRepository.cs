using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class RuleRepository : IRuleRepository
{
    private readonly ManagementDbContext _context;

    public RuleRepository(ManagementDbContext context)
    {
        _context = context;
    }

    // Buscamos por la clave primaria numérica.
    public async Task<Regla?> GetByIdAsync(int ruleId) => await _context.Reglas.FindAsync(ruleId);

    public async Task<Regla> AddAsync(Regla regla)
    {
        _context.Reglas.Add(regla);
        await _context.SaveChangesAsync();
        return regla;
    }

    public async Task UpdateAsync(Regla regla)
    {
        _context.Entry(regla).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int ruleId)
    {
        var regla = await GetByIdAsync(ruleId);
        if (regla == null) return;
        _context.Reglas.Remove(regla);
        await _context.SaveChangesAsync();
    }
}
