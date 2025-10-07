using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository
{
    public class CategoryRepository(MusicoDbContext dbContext) : IRepository<Category>
    {
        public ValueTask<EntityEntry<Category>> Add(Category entity)
        {
            return dbContext.Categories.AddAsync(entity);
        }

        public void Delete(Category entity)
        {
            dbContext.Categories.Remove(entity);
        }

        public ValueTask<Category?> GetById(int id)
        {
            return dbContext.Categories.FindAsync(id);
        }

        public Task<List<Category>> GetAllAsync()
        {
            return dbContext.Categories.ToListAsync();
        }

        public Task SaveAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
