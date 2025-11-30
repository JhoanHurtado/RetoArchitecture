using ManagementApi.Data;
using ManagementApi.Entities;
using ManagementApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManagementApi.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly ManagementDbContext _context;

    public DeviceRepository(ManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Device?> GetByIdAsync(string id) => await _context.Dispositivos.FindAsync(id);

    public async Task<IEnumerable<Device>> GetAllAsync() => await _context.Dispositivos.ToListAsync();

    public async Task<Device> AddAsync(Device device)
    {
        _context.Dispositivos.Add(device);
        await _context.SaveChangesAsync();
        return device;
    }

    public async Task UpdateAsync(Device device)
    {
        _context.Entry(device).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var device = await _context.Dispositivos.FindAsync(id);
        if (device != null)
        {
            _context.Dispositivos.Remove(device);
            await _context.SaveChangesAsync();
        }
    }
}