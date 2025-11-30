using ManagementApi.Entities;

namespace ManagementApi.Interfaces
{

    public interface IDeviceRepository
    {
        Task<Device?> GetByIdAsync(string id);
        Task<IEnumerable<Device>> GetAllAsync();
        Task<Device> AddAsync(Device device);
        Task UpdateAsync(Device device);
        Task DeleteAsync(string id);
    }
}