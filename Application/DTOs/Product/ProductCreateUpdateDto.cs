namespace Application.DTOs.Product
{
    public class ProductCreateUpdateDto
    {
        public required string Sku { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int ManufacturerId { get; set; }
        public int PrimaryCategoryId { get; set; }
        public ICollection<int> CategoriesIds { get; set; } = [];
    }
}