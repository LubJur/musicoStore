using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CategoryRepository(MusicoDbContext dbContext) : BaseRepository<Category>(dbContext)
{
    private readonly DbSet<Category> _set = dbContext.Set<Category>();
    
    public override async ValueTask<Category?> GetById(int id)
    {
        return await _set
            .Include(p => p.Products)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}