using Domain.Models;

namespace Application.Abstractions
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        ValueTask<TEntity> Add(TEntity entity);
        void Delete(TEntity entity);
        ValueTask<TEntity?> GetById(int id);
        Task<List<TEntity>> GetAllAsync();
        Task SaveAsync();
        IQueryable<TEntity> AsQueryable();
    }

}
