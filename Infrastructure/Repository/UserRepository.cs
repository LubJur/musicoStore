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
/*
    public async Task<User?> Update(User entity)
    {
        var user = await GetById(entity.Id);
        if (user == null)
        {
            return null;
        }
        
        user.Name = entity.Name;
        user.Email = entity.Email;
        user.Surname = entity.Surname;
        user.Role = entity.Role;
        //return dbContext.Users.Update(entity);
    }
*/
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