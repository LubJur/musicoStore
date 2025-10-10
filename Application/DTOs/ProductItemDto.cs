namespace Application.DTOs
{
    public class ProductItemDto
    {
        public int Id { get; set; }
        public required ProductReferenceDto Product { get; set; }
        public int Quantity { get; set; }
    }
}