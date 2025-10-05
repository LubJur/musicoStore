using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class UserRepository(MusicoDbContext dbContext) : IRepository<User>
{
    public void Add(User entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(User entity)
    {
        throw new NotImplementedException();
    }

    public User? GetById(int id)
    {
        throw new NotImplementedException();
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