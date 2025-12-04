namespace WebMVC.Models.Product;

public class ProductInListViewModel
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public required string ImagePath { get; set; }
}