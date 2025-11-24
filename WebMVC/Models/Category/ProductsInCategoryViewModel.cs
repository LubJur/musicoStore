using WebMVC.Models.Product;

namespace WebMVC.Models.Category;

public class ProductsInCategoryViewModel
{
    public required string CategoryName { get; set; }
    public required IEnumerable<ProductInListViewModel> Products { get; set; }
}