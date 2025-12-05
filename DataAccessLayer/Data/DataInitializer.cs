using Bogus;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public static class DataInitializer
    {
        private const int SeedInt = 1234;
        private static readonly Faker F = new();
        private static readonly DateTime RefDate = new(2025, 10, 10, 0, 0, 0, DateTimeKind.Utc);

        private static readonly string[] CategoryNames =
        [
            "Electric Guitars", "Acoustic Guitars", "Bass Guitars", "Drum Kits",
            "Digital Pianos", "Synthesizers", "Audio Interfaces", "Microphones", "Headphones",
            "Mixers", "Speakers"
        ];

        public static void Seed(this ModelBuilder modelBuilder)
        {
            Randomizer.Seed = new Random(SeedInt);

            var users = PrepareUserModels(10);
            var carts = PrepareCartsModels(10);
            var categories = PrepareCategoryModels();
            var manufacturers = PrepareManufacturerModels(10);
            var products = PrepareProductModels(20);

            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<Manufacturer>().HasData(manufacturers);
            modelBuilder.Entity<Product>().HasData(products);
            modelBuilder.Entity<Cart>().HasData(carts);
        }

        private static List<User> PrepareUserModels(int amount)
        {
            var result = new List<User>();
            for (int i = 1; i <= amount; i++)  // must start from 1
            {
                var person = new Person();
                result.Add(new User
                {
                    Id = i,
                    IdentityId = "FakeID",
                    Created = F.Date.Recent(refDate: RefDate),
                    Name = person.FirstName,
                    Surname = person.LastName,
                    Email = person.Email,
                    Role = F.Random.Enum<UserRole>(),
                });
            }

            return result;
        }


        private static List<Cart> PrepareCartsModels(int amount)
        {
            var carts = new List<Cart>();
            for (int i = 1; i <= amount; i++)
            {
                carts.Add(new Cart
                {
                    Id = i,
                    UserId = i,
                    Created = F.Date.Recent(refDate: RefDate)
                });
            }

            return carts;
        }

        private static List<Category> PrepareCategoryModels()
        {
            var result = new List<Category>();
            for (int i = 1; i <= CategoryNames.Length; i++)
            {
                result.Add(new Category
                {
                    Id = i,
                    Created = F.Date.Recent(refDate: RefDate),
                    Name = CategoryNames[i - 1],
                });
            }

            return result;
        }

        private static List<Manufacturer> PrepareManufacturerModels(int amount)
        {
            var result = new List<Manufacturer>();
            for (int i = 1; i <= amount; i++)
            {
                result.Add(new Manufacturer
                {
                    Id = i,
                    Created = F.Date.Recent(refDate: RefDate),
                    Name = F.Company.CompanyName(),
                    Country = F.Address.Country()
                });
            }

            return result;
        }

        private static List<Product> PrepareProductModels(int amount)
        {
            var result = new List<Product>();
            
            for (int i = 1; i <= amount; i++)
            {
                result.Add(new Product
                {
                    Id = i,
                    Created = F.Date.Recent(refDate: RefDate),
                    Name = F.Commerce.ProductName(),
                    Sku = F.Commerce.Ean13(),
                    Description = F.Commerce.ProductDescription(),
                    PriceCents = F.Random.Number(1, 10000),
                    Stock = F.Random.Number(0, 100),
                    ManufacturerId = F.Random.Number(1, 10),
                    PrimaryCategoryId = F.Random.Number(1, CategoryNames.Length)
                });
            }

            return result;
        }
    }
}