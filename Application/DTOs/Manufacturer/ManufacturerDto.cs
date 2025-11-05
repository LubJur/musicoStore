using Application.DTOs.Product;

namespace Application.DTOs.Manufacturer
{
    public class ManufacturerDto : ManufacturerBaseDto
    {
        public int Id { get; set; }
        public IEnumerable<ProductNameDto>? Products { get; set; }
    }
}
