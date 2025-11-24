using Application.DTOs.Product;
using Mapster;
using WebMVC.Models.Product;

namespace Application.Mappers;

public class ProductInCategoryMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        /*
        config.NewConfig<ProductDto, ProductInListViewModel>()
            .Map(d => d.TotalPrice, c => CalculateTotalPrice(c))
            .Map(d => d.Items, c => c.ProductItems);
            */
    }
}