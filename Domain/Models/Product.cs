using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Product : AuditableEntity
    {
        [MaxLength(255)]
        public required string Sku { get; set; }
        [MaxLength(255)]
        public required string Name { get; set; }
        [MaxLength(1024)]
        public string? Description { get; set; }
        [Range(0, long.MaxValue)]
        public long PriceCents { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public int ManufacturerId { get; set; }
        public virtual Manufacturer? Manufacturer { get; set; }

        public int PrimaryCategoryId { get; set; }
        public virtual ICollection<Category> Categories { get; set; } = [];
        
        [MaxLength(1024)]
        public string? ImagePath { get; set; }
    }
}