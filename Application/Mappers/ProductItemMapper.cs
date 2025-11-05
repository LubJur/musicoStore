using Application.DTOs.Product;
using Domain.Models;
using Mapster;

namespace Application.Mappers;

public class ProductItemMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ProductItem, ProductItemDto>()
            .Map(d => d.Id, s => s.Id)
            .Map(d => d.Quantity, s => s.Quantity)
            .Map(d => d.Product, s => s.Product == null
                ? null
                : new ProductReferenceDto
                {
                    Id = s.Product.Id,
                    Name = s.Product.Name,
                    Price = s.Product.PriceCents / 100m
                });
    }
}