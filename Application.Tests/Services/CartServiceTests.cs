using Application.Abstractions;
using Application.DTOs.Cart;
using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TestUtilities.MockedUtilities;

namespace Application.Tests.Services;

public class CartServiceTests
{
    private readonly MockedDependencyInjectionBuilder _serviceProviderBuilder;
    
    public CartServiceTests()
    {
        _serviceProviderBuilder = new MockedDependencyInjectionBuilder()
            .AddServices() ;
    }
    
    [Fact]
    public async Task GetByUserId_ReturnsEmptyCart_WhenUserExistsAndHasEmptyCart()
    {
        var repo = Substitute.For<IRepository<User>>();
        var exisitingUser = new User
        {
            Id = 1,
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart()
        };
        
        repo.GetById(1).Returns(exisitingUser);
        
        var sp = _serviceProviderBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<Product>>())
            .AddScoped(Substitute.For<IRepository<Cart>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        var foundCart = await service.GetByUserId(1);
        
        Assert.True(foundCart.Success);
        Assert.NotNull(foundCart.Data);
        Assert.NotNull(foundCart.Data.Items);
        Assert.Empty(foundCart.Data.Items);
        Assert.Equal(0, foundCart.Data.TotalPrice);
    }
}