using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Manufacturer
{
    public class ManufacturerBaseDto
    {
        [StringLength(255)]
        public required string Name { get; set; }
        [StringLength(255)]
        public required string Country { get; set; }
    }
}
