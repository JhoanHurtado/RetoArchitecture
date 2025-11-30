using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class RolRepository : IRolRepository
{
    private readonly ManagementDbContext _context;

    public RolRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Rol>> GetAllAsync() => await _context.Roles.ToListAsync();

    public async Task<Rol?> GetByIdAsync(int id) => await _context.Roles.FindAsync(id);
}
