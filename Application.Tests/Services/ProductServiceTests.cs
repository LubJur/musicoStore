using Application.Abstractions;
using Application.DTOs.Product;
using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TestUtilities.MockedUtilities;

namespace Application.Tests.Services;

public class ProductServiceTests
{
    private readonly MockedDependencyInjectionBuilder _spBuilder = new MockedDependencyInjectionBuilder()
        .AddServices()
        .AddMockdDBContext();

    private Product CreateProduct(int id = 1)
        => new()
        {
            Id = id,
            Sku = "ACG-001",
            Name = "Acoustic Guitar",
            Description = "Nice guitar",
            PriceCents = 19999,
            Stock = 12,
            PrimaryCategoryId = 1,
            ManufacturerId = 1
        };

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var repo = Substitute.For<IRepository<Product>>();
        var existing = CreateProduct();

        repo.GetById(1)
            .Returns(ValueTask.FromResult<Product?>(existing));

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.GetByIdAsync(1);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        var resultDto = result.Data!;

        Assert.Equal(existing.Sku, resultDto.Sku);
        Assert.Equal(existing.Name, resultDto.Name);
        Assert.Equal(existing.Description, resultDto.Description);
        Assert.Equal(existing.PriceCents, resultDto.Price * 100);
        Assert.Equal(existing.Stock, resultDto.Stock);
        Assert.Equal(existing.ManufacturerId, resultDto.ManufacturerId);
        Assert.Equal(existing.PrimaryCategoryId, resultDto.PrimaryCategoryId);
    }

    [Fact]
    public async Task GetByIdAsync_Fails_WhenNotFound()
    {
        var repo = Substitute.For<IRepository<Product>>();

        repo.GetById(999)
            .Returns(ValueTask.FromResult<Product?>(null));

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.GetByIdAsync(999);

        Assert.False(result.Success);
        Assert.Null(result.Data);
        Assert.Equal("Product not found", result.ErrorMessage);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedList()
    {
        var repo = Substitute.For<IRepository<Product>>();

        repo.GetAllAsync().Returns([
            CreateProduct(),
            CreateProduct(2)
        ]);

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.GetAllAsync();

        Assert.True(result.Success);
        Assert.Equal(2, result.Data!.Items.Count);
    }

    [Fact]
    public async Task UpdateAsync_Fails_WhenNotFound()
    {
        var repo = Substitute.For<IRepository<Product>>();
        repo.GetById(5).Returns(ValueTask.FromResult<Product?>(null));

        var dto = new ProductCreateUpdateDto
        {
            Sku = "XYZ",
            Name = "Update",
            Description = "Updated",
            Price = 50m,
            Stock = 1,
            PrimaryCategoryId = 1,
            ManufacturerId = 1
        };

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.UpdateAsync(5, dto);

        Assert.False(result.Success);
        await repo.DidNotReceive().SaveAsync();
    }

    [Fact]
    public async Task CreateAsync_AddsAndMapsAllFields()
    {
        Product? addedEntity = null;

        var repo = Substitute.For<IRepository<Product>>();
        repo.Add(Arg.Any<Product>())
            .Returns(call =>
            {
                addedEntity = call.Arg<Product>();
                return addedEntity;
            });
        repo.SaveAsync().Returns(Task.CompletedTask);

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var dto = new ProductCreateUpdateDto
        {
            Sku = "NEW-001",
            Name = "New Product",
            Description = "A brand new product",
            Price = 199.99m,
            Stock = 10,
            PrimaryCategoryId = 2,
            ManufacturerId = 3
        };
        var result = await svc.CreateAsync(dto);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        var resultDto = result.Data!;

        Assert.Equal(dto.Sku, resultDto.Sku);
        Assert.Equal(dto.Name, resultDto.Name);
        Assert.Equal(dto.Description, resultDto.Description);
        Assert.Equal(dto.Price, resultDto.Price);
        Assert.Equal(dto.Stock, resultDto.Stock);
        Assert.Equal(dto.PrimaryCategoryId, resultDto.PrimaryCategoryId);
        Assert.Equal(dto.ManufacturerId, resultDto.ManufacturerId);

        Assert.NotNull(addedEntity);
        Assert.Equal(dto.Sku, addedEntity!.Sku);
        Assert.Equal(dto.Name, addedEntity.Name);
        Assert.Equal(dto.Description, addedEntity.Description);
        Assert.Equal((long)(dto.Price * 100), addedEntity.PriceCents);
        Assert.Equal(dto.Stock, addedEntity.Stock);
        Assert.Equal(dto.PrimaryCategoryId, addedEntity.PrimaryCategoryId);
        Assert.Equal(dto.ManufacturerId, addedEntity.ManufacturerId);

        await repo.Received(1).SaveAsync();
    }

    [Fact]
    public async Task UpdateAsync_MapsAndSaves_WhenFound()
    {
        var repo = Substitute.For<IRepository<Product>>();
        var found = CreateProduct(10);

        repo.GetById(10)
            .Returns(ValueTask.FromResult<Product?>(found));

        var dto = new ProductCreateUpdateDto
        {
            Sku = "UPDATED-001",
            Name = "Updated Product",
            Description = "New desc",
            Price = 99.99m,
            Stock = 5,
            PrimaryCategoryId = 2,
            ManufacturerId = 3
        };

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.UpdateAsync(10, dto);

        Assert.True(result.Success);

        Assert.Equal("UPDATED-001", found.Sku);
        Assert.Equal("Updated Product", found.Name);
        Assert.Equal("New desc", found.Description);
        Assert.Equal(9999, found.PriceCents);
        Assert.Equal(5, found.Stock);
        Assert.Equal(2, found.PrimaryCategoryId);
        Assert.Equal(3, found.ManufacturerId);

        await repo.Received(1).SaveAsync();
    }

    [Fact]
    public async Task DeleteAsync_Fails_WhenNotFound()
    {
        var repo = Substitute.For<IRepository<Product>>();

        repo.GetById(99)
            .Returns(ValueTask.FromResult<Product?>(null));

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.DeleteAsync(99);

        Assert.False(result.Success);
        repo.DidNotReceive().Delete(Arg.Any<Product>());
        await repo.DidNotReceive().SaveAsync();
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndSaves_WhenFound()
    {
        var repo = Substitute.For<IRepository<Product>>();
        var found = CreateProduct(3);

        repo.GetById(3)
            .Returns(ValueTask.FromResult<Product?>(found));

        var sp = _spBuilder
            .AddScoped(repo)
            .AddScoped(Substitute.For<IRepository<Category>>())
            .Create();

        using var scope = sp.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IProductService>();

        var result = await svc.DeleteAsync(3);

        Assert.True(result.Success);
        repo.Received(1).Delete(found);
        await repo.Received(1).SaveAsync();
    }
}