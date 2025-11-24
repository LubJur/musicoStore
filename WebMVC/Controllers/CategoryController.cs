using Application.DTOs.Product;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers;

[Route("category")]
public class CategoryController(IProductService productService, ICategoryService categoryService) : Controller
{
    private readonly IProductService _productService = productService;
    private readonly ICategoryService _categoryService = categoryService;

    [HttpGet]
    public async Task<IActionResult> ProductsInCategory(int categoryId)
    {
        var parameters = new ProductQueryParameters
        {
            Categories = [
                
            ]
        };
        var found = await _productService.GetFilteredAsync();
        if (found.Success)
        {
            return View(found.Data.Adapt<>());
        }
        return NotFound();
    }
}