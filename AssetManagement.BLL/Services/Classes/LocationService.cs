using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using AssetManagement.DAL.Data.Repositories.Interfaces;
using AssetManagement.DAL.Models.LocationModule;

namespace AssetManagement.BLL.Services.Classes
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _uow;

        public LocationService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task CreateAsync(LocationDto locationDto)
        {
            _uow.Locations.Add(new Location
            {
                Name = locationDto.Name,
                Description = locationDto.Description
            });
            await _uow.SaveChangesAsync();
        }
        

        public async Task<bool> DeleteAsync(int id)
        {
            var location = await _uow.Locations.GetByIdAsync(id);
            if (location is null) return false;
            if(await _uow.Assets.AnyAsync(a => a.LocationId == id)) return false;

            _uow.Locations.Delete(location);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<LocationDto>> GetAllAsync()
        {
            var items = await _uow.Locations.GetAllAsync();
            return items.Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Description = l.Description
            });
            
        }

        public async Task<LocationDto?> GetByIdAsync(int id)
        {
            var location = await _uow.Locations.GetByIdAsync(id);
            return location is null ? null : new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Description = location.Description
            };
        }

        public async Task<bool> UpdateAsync(LocationDto locationDto)
        {
            var location = await _uow.Locations.GetByIdAsync(locationDto.Id);
            if (location is null) return false;

            location.Name = locationDto.Name;
            location.Description = locationDto.Description;
            _uow.Locations.Update(location);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
