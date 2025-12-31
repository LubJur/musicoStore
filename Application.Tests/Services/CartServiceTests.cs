using Application.Abstractions;
using Application.DTOs.Cart;
using Application.DTOs.GiftCard;
using Application.DTOs.Order;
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
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart()
        };
        
        repo.GetById(1).Returns(existingUser);
        
        var sp = _serviceProviderBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<Product>>())
            .AddScoped(Substitute.For<IRepository<Cart>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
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
    
    [Fact]
    public async Task AddProductToCart_ReturnsCartWithAddedItem_WhenUserExistsAndHasEmptyCart()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart()
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 1
        };
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();

        var addToCartDto = new AddToCartRequestDto()
        {
            ProductId = 1,
            Quantity = 1
        };
        
        var result = await service.AddProductToCart(1, addToCartDto);
        
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.Items);
        Assert.Single(result.Data.Items); 
        await cartRepo.Received(1).SaveAsync();
    }
    
    
    [Fact]
    public async Task AddProductToCart_ReturnsError_WhenUserHasEmptyCartAndItemDoesntExist()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart()
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();

        var addToCartDto = new AddToCartRequestDto()
        {
            ProductId = 1,
            Quantity = 1
        };
        
        var result = await service.AddProductToCart(1, addToCartDto);
        
        Assert.False(result.Success);
    }
    
    
    [Fact]
    public async Task ChangeProductQuantity_ReturnsCartWithChangedProductQuantity_WhenProductExistsInCart()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart
                    {
                        Id = 1,
                        ProductId = 1,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 2
        };
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        
        var result = await service.ChangeProductQuantityInCart(1, 1, 2);
        
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.Items);
        Assert.Single(result.Data.Items);
        Assert.Equal(2, result.Data.Items.First().Quantity);
        await cartRepo.Received(1).SaveAsync();
    }
    
    
    [Fact]
    public async Task ChangeProductQuantity_ReturnsError_WhenProductDoesntExistsInCart()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart
                    {
                        Id = 1,
                        ProductId = 1,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 2
        };
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        
        var result = await service.ChangeProductQuantityInCart(1, 2, 2);

        Assert.False(result.Success);
    }
    
    
    [Fact]
    public async Task ChangeProductQuantity_ReturnsError_WhenProductDoesntHaveEnoughStock()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart
                    {
                        Id = 1,
                        ProductId = 1,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 1
        };
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        
        var result = await service.ChangeProductQuantityInCart(1, 1, 2);
        
        Assert.False(result.Success);
    }
    
    
    [Fact]
    public async Task RemoveProductFromCart_ReturnsOk_WhenProductExistsInCart()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart
                    {
                        Id = 1,
                        ProductId = 1,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(Substitute.For<IRepository<Product>>())
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        
        var result = await service.RemoveProductFromCart(1, 1);
        
        Assert.True(result.Success);
        await cartRepo.Received(1).SaveAsync();
    }
    
    
    [Fact]
    public async Task RemoveProductFromCart_ReturnsError_WhenProductDoesntExistsInCart()
    {
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart
                    {
                        Id = 1,
                        ProductId = 1,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(Substitute.For<IRepository<Product>>())
            .AddScoped(cartRepo)
            .AddScoped(Substitute.For<IRepository<Order>>())
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();
        
        var result = await service.RemoveProductFromCart(1, 2);
        
        Assert.False(result.Success);
    }
    
    
    [Fact]
    public async Task CreateOrderFromCart_ReturnsNewOrder_WhenCartHasValidItems()
    {
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 1
        };
        
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart()
                    {
                        Id = 1,
                        ProductId = 1,
                        Product = existingProduct,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        var orderRepo = Substitute.For<IRepository<Order>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(orderRepo)
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();

        var orderModel = new CreateOrderRequestDto
        {
            ItemIds = [1]
        };
        
        var result = await service.CreateOrderFromCart(1, orderModel);
        
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.Items);
        Assert.Single(result.Data.Items);
        Assert.Equal(1, result.Data.Items.First().Quantity);
        await cartRepo.Received(1).SaveAsync();
        await orderRepo.Received(1).SaveAsync();
    }
    
    
    [Fact]
    public async Task CreateOrderFromCart_ReturnsError_WhenOrderHasItemsThatAreNotInCart()
    {
        var existingProduct = new Product
        {
            Id = 1,
            Name = "Guitar",
            PriceCents = 0,
            Sku = "someSku",
            Stock = 1
        };
        
        var userRepo = Substitute.For<IRepository<User>>();
        var existingUser = new User
        {
            Id = 1,
            IdentityId = "FakeID",
            Email = "john@yahoo.com",
            Name = "John",
            Surname = "Smith",
            Role = UserRole.User,
            Cart = new Cart
            {
                ProductItems =
                [
                    new ProductItemInCart()
                    {
                        Id = 1,
                        ProductId = 1,
                        Product = existingProduct,
                        Quantity = 1
                    }
                ]
            }
        };
        userRepo.GetById(1).Returns(existingUser);
        
        var productRepo = Substitute.For<IRepository<Product>>();
        
        productRepo.GetById(1).Returns(existingProduct);
        
        var cartRepo = Substitute.For<IRepository<Cart>>();
        var orderRepo = Substitute.For<IRepository<Order>>();
        
        var sp = _serviceProviderBuilder
            .AddScoped(userRepo)
            .AddScoped(productRepo)
            .AddScoped(cartRepo)
            .AddScoped(orderRepo)
            .AddScoped(Substitute.For<IRepository<GiftCard>>())
            .Create();
        using var scope = sp.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICartService>();

        var orderModel = new CreateOrderRequestDto
        {
            ItemIds = [1, 2]
        };
        
        var result = await service.CreateOrderFromCart(1, orderModel);
        
        Assert.False(result.Success);
    }
}