using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public class MusicoDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        
        public MusicoDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();
        }

    }
}
