namespace Application.DTOs.Order
{
    public class CreateOrderRequestDto
    {
        public IEnumerable<int> ItemIds { get; set; } = [];
    }
}