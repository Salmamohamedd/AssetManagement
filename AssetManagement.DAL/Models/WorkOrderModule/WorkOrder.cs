using AssetManagement.DAL.Models.AssetModule;
using AssetManagement.DAL.Models.IdentityModule;
using AssetManagement.DAL.Models.Shared;

namespace AssetManagement.DAL.Models.WorkOrderModule
{
    public class WorkOrder: BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
        public DateTime? CompletedAt { get; set; }
        public int AssetId { get; set; }
        public Asset? Asset { get; set; }
        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }

    }
}
