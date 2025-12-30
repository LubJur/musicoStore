using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class GiftCard : BaseEntity
{
    [MaxLength(255)] public required string CouponCode { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public DateTime? DateUsed { get; set; }
    public decimal PriceReduction { get; set; }
    public bool Used { get; set; }
    public int? UsedById { get; set; }
    public virtual User? UsedBy { get; set; }
    
    public virtual ICollection<Cart> Carts { get; set; } = [];
    public virtual ICollection<Order> Orders { get; set; } = [];
}