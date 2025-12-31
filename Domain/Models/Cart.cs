namespace Domain.Models;

public class Cart : BaseEntity
{
    public int UserId { get; set; }
    public virtual User? User { get; set; }
    public int? GiftCardId { get; set; }
    public virtual GiftCard? GiftCard { get; set; }
    public virtual ICollection<ProductItemInCart> ProductItems { get; set; } = [];
}