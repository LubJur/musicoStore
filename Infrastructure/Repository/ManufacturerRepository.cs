using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository
{
    public class ManufacturerRepository(MusicoDbContext dbContext) : IRepository<Manufacturer>
    {
        public ValueTask<EntityEntry<Manufacturer>> Add(Manufacturer entity)
        {
            return dbContext.Manufacturers.AddAsync(entity);
        }

        public void Delete(Manufacturer entity)
        {
            dbContext.Manufacturers.Remove(entity);
        }

        public ValueTask<Manufacturer?> GetById(int id)
        {
            return dbContext.Manufacturers.FindAsync(id);
        }

        public Task<List<Manufacturer>> GetAllAsync()
        {
            return dbContext.Manufacturers.ToListAsync();
        }

        public Task SaveAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
