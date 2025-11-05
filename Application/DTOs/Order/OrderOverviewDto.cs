using Domain.Enums;

namespace Application.DTOs.Order;

public class OrderOverviewDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public DateTime Created { get; set; }
}