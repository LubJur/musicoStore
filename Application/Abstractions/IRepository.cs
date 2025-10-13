using Domain.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Application.Abstractions
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        ValueTask<EntityEntry<TEntity>> Add(TEntity entity);
        void Delete(TEntity entity);
        ValueTask<TEntity?> GetById(int id);
        Task<List<TEntity>> GetAllAsync();

        // TODO: Extract this to UnitOfWork maybe?
        Task SaveAsync();
        IQueryable<TEntity> AsQueryable();
    }

}
