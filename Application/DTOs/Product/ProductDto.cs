using System.ComponentModel.DataAnnotations;
using Application.DTOs.Category;

namespace Application.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        [StringLength(255)]
        public required string Sku { get; set; }
        [StringLength(255)]
        public required string Name { get; set; }
        [StringLength(1024)]
        public string? Description { get; set; }
        private decimal _price;
        public decimal Price
        {
            get =>  _price; 
            set => _price = value < 0 ? 0 : value;
        }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public int ManufacturerId { get; set; }
        public int PrimaryCategoryId { get; set; }
        public ICollection<CategoryDto> Categories { get; set; } = [];
        [StringLength(1024)]
        public string? ImagePath { get; set; }
    }
}