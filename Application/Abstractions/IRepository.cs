using Domain.Models;

namespace Application.Abstractions
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        void Add(TEntity entity);
        void Delete(TEntity entity);
        TEntity? GetById(int id);
        IEnumerable<TEntity> GetAll();
        Task SaveAsync();
    }

}
