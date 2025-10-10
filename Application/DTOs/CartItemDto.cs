namespace Application.DTOs
{
    public class CartItemDto
    {
        public int Id { get; set; }
        public ProductCartDto Product { get; set; }
        public int Quantity { get; set; }
    }
}