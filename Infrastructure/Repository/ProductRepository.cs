using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductRepository(MusicoDbContext dbContext) : BaseRepository<Product>(dbContext)
{
    private readonly DbSet<Product> _set = dbContext.Set<Product>();
    
    public override async ValueTask<Product?> GetById(int id)
    {
        return await _set
            .Include(p => p.Categories)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
    
    public override async Task<List<Product>> GetAllAsync()
    {
        return await _set
            .Include(p => p.Categories)
            .ToListAsync();
    }
}