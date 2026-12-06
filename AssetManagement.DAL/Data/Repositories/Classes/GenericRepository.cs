using AssetManagement.DAL.Data.Context;
using AssetManagement.DAL.Data.Repositories.Interfaces;
using AssetManagement.DAL.Models.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AssetManagement.DAL.Data.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _set;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public void Add(T entity) => _set.Add(entity);

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
            => _set.AnyAsync(predicate);

        public void Delete(T entity) => _set.Remove(entity);

        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public IQueryable<T> GetQueryable() => _set.AsQueryable();

        public void Update(T entity) => _set.Update(entity);
    }
}
