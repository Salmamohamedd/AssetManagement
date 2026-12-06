using AssetManagement.DAL.Models.AssetModule;
using AssetManagement.DAL.Models.LocationModule;
using AssetManagement.DAL.Models.WorkOrderModule;

namespace AssetManagement.DAL.Data.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Asset> Assets { get; }
        IGenericRepository<Location> Locations { get; }
        IGenericRepository<WorkOrder> WorkOrders { get; }
        Task<int> SaveChangesAsync();
    }
}
