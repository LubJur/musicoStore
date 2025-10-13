using Domain.Enums;

namespace Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public DateTime Created { get; set; }
        public IEnumerable<ProductItemDto>? Items { get; set; } = [];
    }
}