using Application.DTOs.Category;
using Application.DTOs.Manufacturer;

namespace WebMVC.Models.Product;

public class ProductDetailViewModel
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
    
    public required ManufacturerDto Manufacturer { get; set; }
    
    public required CategoryDto PrimaryCategory { get; set; }
    public required ICollection<CategoryDto> Categories { get; set; }
    
    public string? ImagePath { get; set; }
}