namespace Application.DTOs
{
    public class CartDto
    {
        public IEnumerable<ProductItemDto>? Items { get; set; } = [];
        public decimal TotalPrice { get; set; } = 0;
    }
}