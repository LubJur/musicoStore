using Application.DTOs.Cart;
using Domain.Models;
using Mapster;

namespace Application.Mappers;

public class CartMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Cart, CartDto>()
            .Map(d => d.TotalPrice, c => CalculateTotalPrice(c))
            .Map(d => d.GiftCard, c => c.GiftCard)
            .Map(d => d.Items, c => c.ProductItems);
    }

    private static decimal CalculateTotalPrice(Cart cart)
    {
        return decimal.Max(0m,
            (cart.ProductItems)
            .Sum(i => i.Product != null ? i.Product.PriceCents * i.Quantity / 100m : 0m) -
            (cart.GiftCard?.PriceReduction ?? 0m));
    }
}