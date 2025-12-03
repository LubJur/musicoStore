using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public class MvcIDbContext(DbContextOptions<MvcIDbContext> options) 
        : IdentityDbContext<LocalIdentityUser>(options)
    {
    }
}