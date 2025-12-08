using Domain.Enums;
using Domain.Models;

namespace TestUtilities.TestData
{
    public static class TestDataHelper
    {
        public static IEnumerable<User> GetFakeUsers()
        {
            var user1 = new User
            {
                Id = 1,
                IdentityId = "FakeID",
                Email = "alice.admin@example.com",
                Name = "Alice",
                Surname = "Admin",
                Role = UserRole.Admin
            };

            var user2 = new User
            {
                Id = 2,
                IdentityId = "FakeID",
                Email = "bob.user@example.com",
                Name = "Bob",
                Surname = "User",
                Role = UserRole.User
            };

            var user3 = new User
            {
                Id = 3,
                IdentityId = "FakeID",
                Email = "carol.guest@example.com",
                Name = "Carol",
                Surname = "Guest",
                Role = UserRole.User
            };

            return [user1, user2, user3];
        }

        public static IEnumerable<Category> GetFakeCategories()
        {
            var category1 = new Category
            {
                Id = 1,
                Name = "Guitars"
            };
            var category2 = new Category
            {
                Id = 2,
                Name = "Pianos"
            };
            var category3 = new Category
            {
                Id = 3,
                Name = "Drums"
            };
            return [category1, category2, category3];
        }

        public static IEnumerable<Manufacturer> GetFakeManufacturers()
        {
            var manufacturer1 = new Manufacturer
            {
                Id = 1,
                Name = "Yamaha",
                Country = "Japan"
            };
            var manufacturer2 = new Manufacturer
            {
                Id = 2,
                Name = "Fender",
                Country = "USA"
            };
            var manufacturer3 = new Manufacturer
            {
                Id = 3,
                Name = "Roland",
                Country = "Japan"
            };
            return [manufacturer1, manufacturer2, manufacturer3];
        }

        public static IEnumerable<Product> GetFakeProducts()
        {
            var product1 = new Product
            {
                Id = 1,
                Sku = "ACG-001",
                Name = "Acoustic Guitar",
                Description = "A high-quality acoustic guitar.",
                PriceCents = 19999,
                PrimaryCategoryId = 1,
                ManufacturerId = 1
            };
            var product2 = new Product
            {
                Id = 2,
                Sku = "ELP-002",
                Name = "Electric Piano",
                Description = "A versatile electric piano.",
                PriceCents = 49999,
                PrimaryCategoryId = 2,
                ManufacturerId = 2
            };
            var product3 = new Product
            {
                Id = 3,
                Sku = "DRM-003",
                Name = "Drum Set",
                Description = "A complete drum set for beginners.",
                PriceCents = 29999,
                PrimaryCategoryId = 3,
                ManufacturerId = 3
            };
            return [product1, product2, product3];
        }
    }
}
