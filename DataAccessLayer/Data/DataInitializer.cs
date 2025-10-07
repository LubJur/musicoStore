using Bogus;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public static class DataInitializer
    {
        private const int SeedInt = 1234;
        
        private static readonly string[] CategoryNames =
        [
            "Electric Guitars", "Acoustic Guitars", "Bass Guitars", "Drum Kits", 
            "Digital Pianos", "Synthesizers", "Audio Interfaces", "Microphones", "Headphones",
            "Mixers","Speakers"
        ];

        public static void Seed(this ModelBuilder modelBuilder)
        {
            Randomizer.Seed = new Random(SeedInt);
            
            var users = PrepareUserModels();
            var categories = PrepareCategoryModels();
            var manufacturers = PrepareManufacturerModels();

            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<Manufacturer>().HasData(manufacturers);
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

        private static List<Manufacturer> PrepareManufacturerModels()
        {
            var faker = new Bogus.Faker();
            
            var result = new List<Manufacturer>();
            for (int i = 1; i <= 10; i++)
            {
                result.Add(new Manufacturer
                {
                    Id = i,
                    Created = new DateTime(2025, 9, i % 28),
                    Name = faker.Company.CompanyName(),
                    Country = faker.Address.Country()
                });
            }
            return result;
        }
    }
}
