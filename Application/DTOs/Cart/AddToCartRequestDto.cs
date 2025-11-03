using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cart;

public class AddToCartRequestDto
{
    public int ProductId { get; set; }
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
}