namespace Domain.Models
{
    public class Product : BaseEntity
    {
        public string Sku { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public long PriceCents { get; set; }
        public int Stock { get; set; }

        public int ManufacturerId { get; set; }
        public virtual Manufacturer? Manufacturer { get; set; }

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        // TODO
        // public ICollection<CartItem> CartItems
        // public ICollection<OrderItem> OrderItems
    }
}
