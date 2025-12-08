using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Controllers.Category;

namespace WebMVC.Models.Category;

public class CategoryNameViewModel
{
    [Required]
    [StringLength(255)]
    [Remote(action:"VerifySameName", controller:"CategoryCreateController")]
    public string? Name { get; set; }
}