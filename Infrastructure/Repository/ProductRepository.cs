using Domain.Models;
using DataAccessLayer.Data;
using Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository
{
    public class ProductRepository(MusicoDbContext dbContext) : IRepository<Product>
    {
        public ValueTask<EntityEntry<Product>> Add(Product entity)
        {
            return dbContext.Products.AddAsync(entity);
        }

        public void Delete(Product entity)
        {
            dbContext.Products.Remove(entity);
        }

        public ValueTask<Product?> GetById(int id)
        {
            return dbContext.Products.FindAsync(id);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return dbContext.Products.ToListAsync();
        }

        public Task SaveAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
