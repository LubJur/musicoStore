using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Category : BaseEntity
    {
        [MaxLength(255)]
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; } = [];
    }
}
