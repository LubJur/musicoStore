namespace Application.DTOs
{
    public class AddressDto
    {
        public string? ZipCode { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public required string Country { get; set; }
    }
}