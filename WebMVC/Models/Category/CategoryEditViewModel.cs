using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Category;

public class CategoryEditViewModel
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [StringLength(255)]
    public required string Name { get; set; }
}