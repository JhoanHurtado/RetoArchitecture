using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class PropietarioRepository : IPropietarioRepository
{
    private readonly ManagementDbContext _context;

    public PropietarioRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Propietario>> GetAllAsync() => await _context.Propietarios.ToListAsync();

    public async Task<Propietario?> GetByIdAsync(int id) => await _context.Propietarios.FindAsync(id);

    public async Task<Propietario> AddAsync(Propietario propietario)
    {
        _context.Propietarios.Add(propietario);
        await _context.SaveChangesAsync();
        return propietario;
    }

    public async Task UpdateAsync(Propietario propietario)
    {
        _context.Entry(propietario).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var propietario = await _context.Propietarios.FindAsync(id);
        if (propietario == null) return;
        _context.Propietarios.Remove(propietario);
        await _context.SaveChangesAsync();
    }
}
