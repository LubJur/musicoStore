using DataAccessLayer.Data;
using Domain.Models;

namespace Infrastructure.Repository;

public class GiftCardRepository(MusicoDbContext dbContext) : BaseRepository<GiftCard>(dbContext)
{
    
}