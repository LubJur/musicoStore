using System.ComponentModel.DataAnnotations;
using Application.DTOs.Category;

namespace WebMVC.Models.Category;

public class CategoryListViewModel
{
    public List<CategoryDto> Categories { get; set; } = [];
    
    [Required]
    [StringLength(255)]
    public string? Name { get; set; }
}