using Application.DTOs.Product;

namespace Application.DTOs
{
    public class ManufacturerDto
    {
        public required string Name { get; set; }
        public required string Country { get; set; }
        public IEnumerable<ProductDto>? Products { get; set; }
    }
}
