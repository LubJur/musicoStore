using Application.DTOs.Product;

namespace Application.DTOs.Category;

public class CategoryProductDto : CategoryDto
{
    public required IEnumerable<ProductDto> Products { get; set; }
}