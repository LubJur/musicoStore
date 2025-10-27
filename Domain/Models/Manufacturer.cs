using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Manufacturer : BaseEntity
    {
        [MaxLength(255)]
        public string Name { get; set; }
        [MaxLength(255)]
        public string Country { get; set; }
        public virtual ICollection<Product> Products { get; } = [];
    }
}
