using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public static class DataInitializer
    {
        private static readonly string[] CategoryNames =
        [
            "Electric Guitars", "Acoustic Guitars", "Bass Guitars", "Drum Kits", 
            "Digital Pianos", "Synthesizers", "Audio Interfaces", "Microphones", "Headphones",
            "Mixers","Speakers"
        ];

        public static void Seed(this ModelBuilder modelBuilder)
        {
            var users = PrepareUserModels();
            var categories = PrepareCategoryModels();

            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<Category>().HasData(categories);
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
                    Created = new DateTime(2025, 10, i % 28),
                    Name = person.FirstName,
                    Surname = person.LastName,
                    Email = person.Email,
                    Role = i % 2 == 0 ? UserRole.Admin : UserRole.User
                });
            }
            return result;
        }

        private static List<Category> PrepareCategoryModels()
        {
            var result = new List<Category>();
            for (int i = 1; i <= CategoryNames.Length; i++)
            {
                result.Add(new Category
                {
                    Id = i,
                    Created = new DateTime(2025, 8, i % 28),
                    Name = CategoryNames[i - 1],
                });
            }
            return result;
        }
    }
}
