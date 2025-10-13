namespace Domain.Models;

public class ProductItemInCart : ProductItem
{
    public int CartId { get; set; }
    public virtual Cart? Cart { get; set; }
}