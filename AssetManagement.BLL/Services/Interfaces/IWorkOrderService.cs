using AssetManagement.BLL.DTOs;
using AssetManagement.DAL.Models.WorkOrderModule;

namespace AssetManagement.BLL.Services.Interfaces
{
    public interface IWorkOrderService
    {
        Task<IEnumerable<WorkOrderDto>> GetAllAsync();
        Task<WorkOrderDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(WorkOrderDto workOrderDto);
        Task<bool> UpdateAsync(WorkOrderDto workOrderDto);
        Task<(bool Success, string? Error)> ChangeStatusAsync(int id, WorkOrderStatus newStatus);
        Task<bool> AssignAsync(int id, string technicianId);
    }
}
