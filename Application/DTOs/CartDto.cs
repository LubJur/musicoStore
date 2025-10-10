namespace Application.DTOs
{
    public class CartDto
    {
        public IEnumerable<CartItemDto>? Items { get; set; } = [];
        public decimal TotalPrice { get; set; } = 0;
    }
}