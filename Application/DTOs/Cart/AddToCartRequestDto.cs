namespace Application.DTOs.Cart;

public class AddToCartRequestDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}