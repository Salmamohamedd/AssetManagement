using AssetManagement.DAL.Models.LocationModule;
using AssetManagement.DAL.Models.Shared;
using AssetManagement.DAL.Models.WorkOrderModule;

namespace AssetManagement.DAL.Models.AssetModule
{
    public class Asset : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Category { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Active;
        public DateTime PurchaseDate { get; set; }
        public int LocationId { get; set; }
        public Location? Location { get; set; }
        public ICollection<WorkOrder> WorkOrders { get; set; } = [];

    }
}
