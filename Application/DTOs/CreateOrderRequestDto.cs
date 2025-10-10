namespace Application.DTOs
{
    public class CreateOrderRequestDto
    {
        public IEnumerable<int> ItemIds { get; set; } = [];
    }
}