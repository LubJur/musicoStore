namespace Application.DTOs
{
    public class ProductCartDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}
