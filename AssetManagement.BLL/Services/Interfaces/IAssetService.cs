using AssetManagement.BLL.DTOs;

namespace AssetManagement.BLL.Services.Interfaces
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetDto>> GetAllAsync();
        Task<AssetDto?> GetByIdAsync(int id);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task CreateAsync(AssetDto assetDto);
        Task<bool> UpdateAsync(AssetDto assetDto);
        Task<bool> DeleteAsync(int id);  // false if it still has work orders
    }
}
