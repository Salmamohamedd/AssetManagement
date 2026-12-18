using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using AssetManagement.DAL.Data.Repositories.Interfaces;
using AssetManagement.DAL.Models.WorkOrderModule;

namespace AssetManagement.BLL.Services.Classes
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly IUnitOfWork _uow;

        public WorkOrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        private static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions = new()
        {
            [WorkOrderStatus.Open] = new[] { WorkOrderStatus.InProgress },
            [WorkOrderStatus.InProgress] = new[] { WorkOrderStatus.Completed },
            [WorkOrderStatus.Completed] = Array.Empty<WorkOrderStatus>()
        };

        public async Task<(bool Success, string? Error)> ChangeStatusAsync(int id, WorkOrderStatus newStatus)
        {
            var order = await _uow.WorkOrders.GetByIdAsync(id);
            if (order is null) return (false, "Work order not found.");

            if (!AllowedTransitions[order.Status].Contains(newStatus))
                return (false, $"A work order cannot move from {order.Status} to {newStatus}.");

            order.Status = newStatus;
            if (newStatus == WorkOrderStatus.Completed)
                order.CompletedAt = DateTime.UtcNow;

            _uow.WorkOrders.Update(order);
            await _uow.SaveChangesAsync();
            return (true, null);

        }

        public async Task<bool> CreateAsync(WorkOrderDto dto)
        {
            if (await _uow.Assets.GetByIdAsync(dto.AssetId) is null) return false;

            var order = new WorkOrder
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = WorkOrderStatus.Open,
                AssetId = dto.AssetId
            };

            _uow.WorkOrders.Add(order);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<WorkOrderDto>> GetAllAsync()
        {
            var orders = await _uow.WorkOrders.GetAllAsync();
            var assetNames = (await _uow.Assets.GetAllAsync()).ToDictionary
                (a => a.Id, a => $"{a.Code} - {a.Name}");

            return orders
                .OrderByDescending(w => w.CreatedOn)
                .Select(w => ToDto(w, assetNames.GetValueOrDefault(w.AssetId)));
        }

        public async Task<WorkOrderDto?> GetByIdAsync(int id)
        {
            var order = await _uow.WorkOrders.GetByIdAsync(id);
            if (order is null) return null;

            var asset = await _uow.Assets.GetByIdAsync(order.AssetId);
            return ToDto(order, asset is null ? null : $"{asset.Code} - {asset.Name}");
        }

        public async Task<bool> UpdateAsync(WorkOrderDto dto)
        {
            var order = await _uow.WorkOrders.GetByIdAsync(dto.Id);
            if (order is null || order.Status == WorkOrderStatus.Completed) return false;

            order.Title = dto.Title;
            order.Description = dto.Description;
            order.Priority = dto.Priority;

            _uow.WorkOrders.Update(order);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignAsync(int id,string technicianId)
        {
            var order = await _uow.WorkOrders.GetByIdAsync(id);
            if (order is null || order.Status == WorkOrderStatus.Completed) return false;

            order.AssignedToId = technicianId;
            _uow.WorkOrders.Update(order);
            await _uow.SaveChangesAsync();
            return true;
        }

        private static WorkOrderDto ToDto(WorkOrder w, string? assetName) => new()
        {
            Id = w.Id,
            Title = w.Title,
            Description = w.Description,
            Priority = w.Priority,
            Status = w.Status,
            AssetId = w.AssetId,
            AssetName = assetName,
            CreatedOn = w.CreatedOn,
            CompletedAt = w.CompletedAt
        };
    }
}
