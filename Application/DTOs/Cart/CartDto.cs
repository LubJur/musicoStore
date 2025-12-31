using Application.DTOs.GiftCard;
using Application.DTOs.Product;

namespace Application.DTOs.Cart;

public class CartDto
{
    public GiftCardDto? GiftCard { get; set; }
    public IEnumerable<ProductItemDto>? Items { get; set; } = [];
    private decimal _totalPrice;

    public decimal TotalPrice
    {
        get => _totalPrice;
        set => _totalPrice = value < 0 ? 0 : value;
    }
}