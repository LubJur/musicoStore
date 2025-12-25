using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerCreateViewModel
{
    [Required]
    [StringLength(255)]
    public string? Name { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string? Country { get; set; }
}