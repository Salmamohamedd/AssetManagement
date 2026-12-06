using AssetManagement.DAL.Data.Context;
using AssetManagement.DAL.Data.Repositories.Interfaces;
using AssetManagement.DAL.Models.AssetModule;
using AssetManagement.DAL.Models.LocationModule;
using AssetManagement.DAL.Models.WorkOrderModule;

namespace AssetManagement.DAL.Data.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Assets = new GenericRepository<Asset>(context);
            Locations = new GenericRepository<Location>(context);
            WorkOrders = new GenericRepository<WorkOrder>(context);
        }

        public IGenericRepository<Asset> Assets { get; }

        public IGenericRepository<Location> Locations { get; }

        public IGenericRepository<WorkOrder> WorkOrders { get; }

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
