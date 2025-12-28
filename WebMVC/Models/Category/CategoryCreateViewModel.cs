using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Category;

public class CategoryCreateViewModel
{
    [Required]
    [StringLength(255)]
    public string? Name { get; set; }
}