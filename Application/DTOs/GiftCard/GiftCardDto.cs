using Application.DTOs.User;

namespace Application.DTOs.GiftCard;

public class GiftCardDto
{
    public int Id { get; set; }
    public required string CouponCode { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public DateTime DateUsed { get; set; }
    public decimal PriceReduction { get; set; }
    public bool Used { get; set; }
    public UserDto? UsedBy { get; set; }
}