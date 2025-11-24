using Application.DTOs.Product;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Category;
using WebMVC.Models.Product;

namespace WebMVC.Controllers;

[Route("category")]
public class CategoryController(IProductService productService, ICategoryService categoryService) : Controller
{
    [HttpGet("{categoryId:int}")]
    public async Task<IActionResult> ProductsInCategory(int categoryId)
    {
        var filter = new ProductQueryParameters
        {
            CategoriesIds = [categoryId]
        };
        var found = await productService.GetFilteredAsync(filter);
        
        var categoryName = await categoryService.GetByIdAsync(categoryId);

        if (!found.Success || !categoryName.Success || categoryName.Data == null)
        {
            return NotFound();
        }

        var viewModel = new ProductsInCategoryViewModel
        {
            CategoryName = categoryName.Data.Name,
            Products = found.Data!.Data.Adapt<List<ProductInListViewModel>>(),
        };
        
        return View(viewModel);
    }
}