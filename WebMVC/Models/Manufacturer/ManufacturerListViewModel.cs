using System.ComponentModel.DataAnnotations;
using Application.DTOs.Manufacturer;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerListViewModel
{
    public List<ManufacturerDto> Manufacturers { get; set; } = [];
    
    [Required]
    [StringLength(255)]
    public string? Name { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string? Country { get; set; }
}