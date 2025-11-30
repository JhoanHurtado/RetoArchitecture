using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class AutoridadRepository : IAutoridadRepository
{
    private readonly ManagementDbContext _context;

    public AutoridadRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Autoridad>> GetAllAsync() => await _context.Autoridades.ToListAsync();

    public async Task<Autoridad?> GetByIdAsync(int id) => await _context.Autoridades.FindAsync(id);

    public async Task<Autoridad> AddAsync(Autoridad autoridad)
    {
        _context.Autoridades.Add(autoridad);
        await _context.SaveChangesAsync();
        return autoridad;
    }

    public async Task UpdateAsync(Autoridad autoridad)
    {
        _context.Entry(autoridad).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var autoridad = await _context.Autoridades.FindAsync(id);
        if (autoridad == null) return;
        _context.Autoridades.Remove(autoridad);
        await _context.SaveChangesAsync();
    }
}
