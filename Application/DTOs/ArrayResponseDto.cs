namespace Application.DTOs;

public class ArrayResponseDto<T>(List<T> items)
{
    public List<T> Items { get; set; } = items;
}