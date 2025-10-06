using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public static class DataInitializer
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var users = PrepareUserModels();
            
            modelBuilder.Entity<User>().HasData(users);
        }

        private static List<User> PrepareUserModels()
        {
            var result = new List<User>();
            for (int i = 1; i < 10; i++)  // must start from 1
            {
                var person = new Bogus.Person();
                result.Add(new User
                {
                    Id = i,
                    Name = person.FirstName,
                    Surname = person.LastName,
                    Email = person.Email,
                    Role = i % 2 == 0 ? UserRole.Admin : UserRole.User,
                });
            }
            return result;
        }
    }
}
