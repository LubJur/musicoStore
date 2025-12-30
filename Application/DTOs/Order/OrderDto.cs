using Application.DTOs.GiftCard;
using Application.DTOs.Product;
using Domain.Enums;

namespace Application.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public DateTime Created { get; set; }
    public IEnumerable<ProductItemDto>? Items { get; set; } = [];
    public GiftCardDto? GiftCard { get; set; }
    private decimal _totalPrice;

    public decimal TotalPrice
    {
        get => _totalPrice;
        set => _totalPrice = value < 0 ? 0 : value;
    }
}