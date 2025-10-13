using Application.DTOs.Product;

namespace Application.DTOs.Category
{
    public class CategoryDto : CategoryBaseDto
    {
        public int Id { get; set; }
        public IEnumerable<ProductNameDto>? Products { get; set; }
    }
}
