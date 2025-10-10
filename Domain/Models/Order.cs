using Domain.Enums;

namespace Domain.Models;

public class Order : BaseEntity
{
    public int UserId { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public virtual User? User { get; set; }
    public virtual ICollection<ProductItemInOrder>? Items { get; set; } = new List<ProductItemInOrder>();
}