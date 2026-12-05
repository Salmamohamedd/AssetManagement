using AssetManagement.DAL.Models.AssetModule;
using AssetManagement.DAL.Models.Shared;

namespace AssetManagement.DAL.Models.LocationModule
{
    public class Location : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Asset> Assets { get; set; } = [];
    }
}
