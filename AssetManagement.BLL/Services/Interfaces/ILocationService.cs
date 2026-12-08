using AssetManagement.BLL.DTOs;

namespace AssetManagement.BLL.Services.Interfaces
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationDto>> GetAllAsync();
        Task<LocationDto?> GetByIdAsync(int id);
        Task CreateAsync(LocationDto locationDto);
        Task<bool> UpdateAsync(LocationDto locationDto);
        Task<bool> DeleteAsync(int id);  // false if it still has assets

    }
}
