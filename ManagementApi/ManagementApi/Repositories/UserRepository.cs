using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ManagementDbContext _context;

    public UserRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync() => await _context.Usuarios.Include(u => u.Rol).Include(u => u.Propietario).ToListAsync();

    public async Task<User?> GetByIdAsync(Guid id) => await _context.Usuarios.Include(u => u.Rol).Include(u => u.Propietario).FirstOrDefaultAsync(u => u.UsuarioId == id);

    public async Task<User?> FindByEmailAsync(string email) => await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User> AddAsync(User user)
    {
        _context.Usuarios.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _context.Entry(user).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _context.Usuarios.FindAsync(id);
        if (user == null) return;
        _context.Usuarios.Remove(user);
        await _context.SaveChangesAsync();
    }
}