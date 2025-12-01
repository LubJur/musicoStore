using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class BaseRepository<TEntity>(MusicoDbContext dbContext) : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly DbSet<TEntity> _set = dbContext.Set<TEntity>();

        public async ValueTask<TEntity> Add(TEntity entity)
        {
            return (await _set.AddAsync(entity)).Entity;
        }

        public void Delete(TEntity entity)
        {
            _set.Remove(entity);
        }

        public virtual ValueTask<TEntity?> GetById(int id)
        {
            return _set.FindAsync(id);
        }

        public virtual Task<List<TEntity>> GetAllAsync()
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