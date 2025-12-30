using Application.Facades;
using Application.Mappers;
using Application.Query;
using Application.Services;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

public static class ServiceInstaller
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IManufacturerService, ManufacturerService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<IGiftCardService, GiftCardService>();
        services.AddScoped<ICatalogFacade, CatalogFacade>();
        services.AddScoped<OrderQueryHandler>();
        services.AddScoped<ProductQueryHandler>();
        services.AddScoped<GiftCardQueryHandler>();

        TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMapping).Assembly);
        TypeAdapterConfig.GlobalSettings.Scan(typeof(CartMapping).Assembly);
        TypeAdapterConfig.GlobalSettings.Scan(typeof(OrderMapping).Assembly);
        TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductItemMapping).Assembly);

        return services;
    }
}