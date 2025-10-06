using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Repository;

public class UserRepository(MusicoDbContext dbContext) : IRepository<User>
{
    public ValueTask<EntityEntry<User>> Add(User entity)
    {
        return dbContext.Users.AddAsync(entity);
    }

    public void Delete(User entity)
    {
        throw new NotImplementedException();
    }

    public ValueTask<User?> GetById(int id)
    {
        return dbContext.Users.FindAsync(id);
    }

    public Task<List<User>> GetAllAsync()
    {
        return dbContext.Users.ToListAsync();
    }

    public Task SaveAsync()
    {
        return dbContext.SaveChangesAsync();
    }
}