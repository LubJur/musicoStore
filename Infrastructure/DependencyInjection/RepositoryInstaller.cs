using Application.Abstractions;
using Domain.Models;
using Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class RepositoryInstaller
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<Product>), typeof(ProductRepository));
        services.AddScoped(typeof(IRepository<Category>), typeof(CategoryRepository));
        services.AddScoped(typeof(IRepository<User>), typeof(UserRepository));
        services.AddScoped(typeof(IRepository<GiftCard>), typeof(GiftCardRepository));
        services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
        return services;
    }
}
