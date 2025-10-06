using Application.Abstractions;
using Domain.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository
{
    public class ProductRepository : IRepository<Product>
    {
        public ValueTask<EntityEntry<Product>> Add(Product entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Product entity)
        {
            throw new NotImplementedException();
        }

        public Task<List<Product>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public ValueTask<Product?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task SaveAsync()
        {
            throw new NotImplementedException();
        }
    }
}
