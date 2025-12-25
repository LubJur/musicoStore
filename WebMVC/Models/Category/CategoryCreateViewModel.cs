using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Controllers.Category;

namespace WebMVC.Models.Category;

public class CategoryCreateViewModel
{
    [Required]
    [StringLength(255)]
    public string? Name { get; set; }
}