namespace Domain.Models;

public class ProductItemInOrder : ProductItem
{
    public int OrderId { get; set; }
    public virtual Order? Order { get; set; }
}