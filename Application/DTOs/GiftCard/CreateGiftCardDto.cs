namespace Application.DTOs.GiftCard;

public class CreateGiftCardDto
{
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public decimal PriceReduction { get; set; }
}