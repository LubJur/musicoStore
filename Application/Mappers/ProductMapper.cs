using Application.DTOs.Product;
using Domain.Models;
using Mapster;

namespace Application.Mappers
{

    public class ProductMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Product, ProductDto>()
                  .Map(d => d.Price, s => FromCents(s.PriceCents));

            config.NewConfig<ProductDto, Product>()
                  .Map(d => d.PriceCents, s => ToCents(s.Price));
            
            config.NewConfig<Product, ProductCreateUpdateDto>()
                  .Map(d => d.Price, s => FromCents(s.PriceCents));

            config.NewConfig<ProductCreateUpdateDto, Product>()
                  .Map(d => d.PriceCents, s => ToCents(s.Price));
        }

        static long ToCents(decimal price)
        {
            return (long) decimal.Round(price * 100m);
        }

        static decimal FromCents(long cents)
        {
            return cents / 100m;
        }
    }

}
