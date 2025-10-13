using Application.DTOs.Product;

namespace Application.DTOs
{
    public class CategoryDto
    {
        public required string Name { get; set; }
        public IEnumerable<ProductDto>? Products { get; set; }
    }
}
