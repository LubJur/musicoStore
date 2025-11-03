using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class AddressDto
    {
        [StringLength(255)]
        public string? ZipCode { get; set; }
        [StringLength(255)]
        public string? Street { get; set; }
        [StringLength(255)]
        public string? City { get; set; }
        [StringLength(255)]
        public required string Country { get; set; }
    }
}