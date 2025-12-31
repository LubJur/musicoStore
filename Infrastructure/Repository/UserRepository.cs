using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class UserRepository(MusicoDbContext dbContext) : BaseRepository<User>(dbContext)
{
    private readonly DbSet<User> _set = dbContext.Set<User>();

    public override async ValueTask<User?> GetById(int id)
    {
        return await _set
            .Include(u => u.Cart)
            .ThenInclude(c => c!.ProductItems)
            .ThenInclude(pi => pi.Product)
            .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
