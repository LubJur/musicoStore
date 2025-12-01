using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Product;

public class ProductCreateModel
{
    [StringLength(255)]
    public string? Sku { get; set; }
    [StringLength(255)]
    public string? Name { get; set; }
    [StringLength(1024)]
    public string? Description { get; set; }
    private decimal _price;
    public decimal Price
    {
        get =>  _price;
        set => _price = value < 0 ? 0 : value;
    }
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
    
    public string? ManufacturerId { get; set; }
    public List<SelectListItem> Manufacturers { get; set; } = [];
    
    public string? PrimaryCategoryId { get; set; }
    public IEnumerable<string>? CategoriesIds { get; set; }
    public List<SelectListItem> Categories { get; set; } = [];
    
    public string? ImagePath { get; set; }
    public IFormFile? InputImage { get; set; }
}