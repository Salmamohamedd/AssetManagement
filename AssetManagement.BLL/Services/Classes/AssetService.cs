using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using AssetManagement.DAL.Data.Repositories.Interfaces;
using AssetManagement.DAL.Models.AssetModule;

namespace AssetManagement.BLL.Services.Classes
{
    public class AssetService : IAssetService
    {
        private readonly IUnitOfWork _uow;

        public AssetService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return _uow.Assets.AnyAsync(a => a.Code == code && (excludeId == null || a.Id != excludeId));
        }

        public async Task CreateAsync(AssetDto assetDto)
        {
            var asset = new Asset
            {
                Name = assetDto.Name,
                Code = assetDto.Code,
                Category = assetDto.Category,
                Status = assetDto.Status,
                PurchaseDate = assetDto.PurchaseDate,
                LocationId = assetDto.LocationId
            };

            _uow.Assets.Add(asset);
            await _uow.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var asset = await _uow.Assets.GetByIdAsync(id);
            if (asset is null) return false;

            if(await _uow.WorkOrders.AnyAsync(wo => wo.AssetId == id))
            {
                return false; // Cannot delete asset with associated work orders
            }

            _uow.Assets.Delete(asset);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AssetDto>> GetAllAsync()
        {
            var assets = await _uow.Assets.GetAllAsync();
            var locationNames = (await _uow.Locations.GetAllAsync())
                .ToDictionary(l => l.Id, l => l.Name);

            return assets.Select(a => ToDto(a, locationNames.GetValueOrDefault(a.LocationId)));
        }

        public async Task<AssetDto?> GetByIdAsync(int id)
        {
            var asset = await _uow.Assets.GetByIdAsync(id);
            if (asset is null) return null;
            var location = await _uow.Locations.GetByIdAsync(asset.LocationId);
            return ToDto(asset, location?.Name);
        }

        public async Task<bool> UpdateAsync(AssetDto assetDto)
        {
            var asset = await _uow.Assets.GetByIdAsync(assetDto.Id);
            if(asset is null) return false;

            asset.Name = assetDto.Name;
            asset.Code = assetDto.Code;
            asset.Category = assetDto.Category;
            asset.Status = assetDto.Status;
            asset.PurchaseDate = assetDto.PurchaseDate;
            asset.LocationId = assetDto.LocationId;

            _uow.Assets.Update(asset);
            await _uow.SaveChangesAsync();
            return true;
        }

        private static AssetDto ToDto(Asset a, string? locationName) => new AssetDto
        {
            Id = a.Id,
            Name = a.Name,
            Code = a.Code,
            Category = a.Category,
            Status = a.Status,
            PurchaseDate = a.PurchaseDate,
            LocationId = a.LocationId,
            LocationName = locationName
        };
    }
}
