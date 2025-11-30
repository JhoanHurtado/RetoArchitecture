using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly ManagementDbContext _context;

    public VehiculoRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehiculo>> GetAllAsync() => await _context.Vehiculos.ToListAsync();

    public async Task<Vehiculo?> GetByIdAsync(int id) => await _context.Vehiculos.FindAsync(id);

    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo)
    {
        _context.Vehiculos.Add(vehiculo);
        await _context.SaveChangesAsync();
        return vehiculo;
    }

    public async Task UpdateAsync(Vehiculo vehiculo)
    {
        _context.Entry(vehiculo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo == null) return;
        _context.Vehiculos.Remove(vehiculo);
        await _context.SaveChangesAsync();
    }
}
