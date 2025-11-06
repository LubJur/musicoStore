using DataAccessLayer.Data;
using EntityFrameworkCore.Testing.NSubstitute.Helpers;
using Microsoft.EntityFrameworkCore;
using TestUtilities.TestData;

namespace TestUtilities.MockedUtilities
{
    public static class MockedDbContext
    {
        public static string RandomDBName => Guid.NewGuid().ToString();

        public static DbContextOptions<MusicoDbContext> GenerateNewInMemoryDBContextOptons()
        {
            var dbContextOptions = new DbContextOptionsBuilder<MusicoDbContext>()
                .UseInMemoryDatabase(RandomDBName)
                .Options;

            return dbContextOptions;
        }

        public static MusicoDbContext CreateFromOptions(DbContextOptions<MusicoDbContext> options)
        {
            var dbContextToMock = new MusicoDbContext(options);

            var dbContext = new MockedDbContextBuilder<MusicoDbContext>()
                .UseDbContext(dbContextToMock)
                .UseConstructorWithParameters(options)
                .MockedDbContext;

            PrepareData(dbContext);

            return dbContext;
        }

        public static void PrepareData(MusicoDbContext dbContext)
        {
            dbContext.Users.AddRange(TestDataHelper.GetFakeUsers());
            dbContext.Manufacturers.AddRange(TestDataHelper.GetFakeManufacturers());
            dbContext.Categories.AddRange(TestDataHelper.GetFakeCategories());
            dbContext.Products.AddRange(TestDataHelper.GetFakeProducts());

            dbContext.SaveChanges();
        }

    }
}
