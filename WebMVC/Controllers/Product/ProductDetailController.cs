using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Product;

namespace WebMVC.Controllers.Product;

[Route("product")]
public class ProductDetailController(
    IProductService productService,
    IManufacturerService manufacturerService,
    ICategoryService categoryService
    ) : Controller
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Product(int id)
    {
        var foundProduct = await productService.GetByIdAsync(id);
        if (!foundProduct.Success || foundProduct.Data == null)
            return View("Error");
        var product = foundProduct.Data;
        var model = product.Adapt<ProductDetailViewModel>();

        var manufacturer = await manufacturerService.GetByIdAsync(product.ManufacturerId);
        if (!manufacturer.Success || manufacturer.Data == null)
            return View("Error");
        model.Manufacturer = manufacturer.Data;

        var primaryCategory = await categoryService.GetByIdAsync(product.PrimaryCategoryId);
        if (!primaryCategory.Success || primaryCategory.Data == null)
            return View("Error");
        model.PrimaryCategory = primaryCategory.Data;
        
        return View("~/Views/Product/Detail.cshtml", model);
    }
}