using Domain.Models;
using DataAccessLayer.Data;
using Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository
{
    public class BaseRepository<TEntity>(MusicoDbContext dbContext) : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly DbSet<TEntity> _set = dbContext.Set<TEntity>();

        public ValueTask<EntityEntry<TEntity>> Add(TEntity entity)
        {
            return _set.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _set.Remove(entity);
        }

        public ValueTask<TEntity?> GetById(int id)
        {
            return _set.FindAsync(id);
        }

        public Task<List<TEntity>> GetAllAsync()
        {
            return _set.ToListAsync();
        }

        public Task SaveAsync()
        {
            return dbContext.SaveChangesAsync();
        }

        public IQueryable<TEntity> AsQueryable()
        {
            return _set.AsQueryable();
        }
    }
}