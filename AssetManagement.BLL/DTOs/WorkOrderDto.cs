using AssetManagement.DAL.Models.WorkOrderModule;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.BLL.DTOs
{
    public class WorkOrderDto
    {
        public int Id { get; set; }
        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Description { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
        [Display(Name = "Asset")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select an asset.")]
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? CompletedAt { get; set; }
        
    }
}
