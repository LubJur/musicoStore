namespace Domain.Models;

public class ProductItem : BaseEntity
{
    public int Quantity { get; set; }
    public int ProductId { get; set; }
    public virtual Product? Product { get; set; }
}