using Application.DependencyInjection;
using DataAccessLayer.Data;
using Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace TestUtilities.MockedUtilities
{
    public class MockedDependencyInjectionBuilder
    {
        private IServiceCollection _serviceCollection = new ServiceCollection();

        public MockedDependencyInjectionBuilder()
        {
        }

        public MockedDependencyInjectionBuilder AddMockdDBContext()
        {
            _serviceCollection = _serviceCollection
                .AddDbContext<MusicoDbContext>(options => options
                    .UseInMemoryDatabase(MockedDbContext.RandomDBName));

            return this;
        }

        public MockedDependencyInjectionBuilder AddScoped<T>(T objectToRegister)
            where T : class
        {
            _serviceCollection = _serviceCollection
                .AddScoped<T>(_ => objectToRegister);

            return this;
        }

        public MockedDependencyInjectionBuilder AddRepositories()
        {
            _serviceCollection = RepositoryInstaller.AddRepositories(_serviceCollection);

            return this;
        }

        public MockedDependencyInjectionBuilder AddServices()
        {
            _serviceCollection = ServiceInstaller.AddServices(_serviceCollection);

            return this;
        }

        public ServiceProvider Create()
        {
            return _serviceCollection.BuildServiceProvider();
        }
    }
}
