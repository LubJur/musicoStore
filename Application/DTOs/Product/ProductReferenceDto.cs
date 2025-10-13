namespace Application.DTOs.Product
{
    public class ProductReferenceDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}
