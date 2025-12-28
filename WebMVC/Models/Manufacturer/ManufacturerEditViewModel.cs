using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerEditViewModel
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [StringLength(255)]
    public required string Name { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string? Country { get; set; }
}