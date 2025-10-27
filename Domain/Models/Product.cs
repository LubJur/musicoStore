using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Product : BaseEntity
    {
        [MaxLength(255)]
        public required string Sku { get; set; }
        [MaxLength(255)]
        public required string Name { get; set; }
        [MaxLength(1024)]
        public string? Description { get; set; }
        public long PriceCents { get; set; }
        public int Stock { get; set; }

        public int ManufacturerId { get; set; }
        public virtual Manufacturer? Manufacturer { get; set; }

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}