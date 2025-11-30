using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Product;

public class ProductEditModel
{
    public required int Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    private decimal _price;
    public decimal Price
    {
        get =>  _price;
        set => _price = value < 0 ? 0 : value;
    }
    public int Stock { get; set; }
    
    public required string ManufacturerId { get; set; }
    public List<SelectListItem> Manufacturers { get; set; } = [];
    
    public required string PrimaryCategoryId { get; set; }
    public required IEnumerable<string> CategoriesIds { get; set; }
    public List<SelectListItem> Categories { get; set; } = [];
    
    public string? ImagePath { get; set; }
}