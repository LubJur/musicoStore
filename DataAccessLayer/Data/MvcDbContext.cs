using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public class MvcIdentityDbContext(DbContextOptions<MvcIdentityDbContext> options) 
        : IdentityDbContext<LocalIdentityUser>(options)
    {
    }
}