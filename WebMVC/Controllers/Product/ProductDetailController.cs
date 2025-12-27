using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Product;

namespace WebMVC.Controllers.Product;

[Route("product")]
public class ProductDetailController(
    IProductService productService,
    IManufacturerService manufacturerService,
    ICategoryService categoryService,
    IMemoryCache memoryCache
    ) : Controller
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Product(int id)
    {
        string cacheKey = $"productDetail_{id}";
        if (!memoryCache.TryGetValue(cacheKey, out ProductDetailViewModel? model))
        {
            var foundProduct = await productService.GetByIdAsync(id);
            if (!foundProduct.Success || foundProduct.Data == null)
                return View("Error");
            var product = foundProduct.Data;
            model = product.Adapt<ProductDetailViewModel>();

            var manufacturer = await manufacturerService.GetByIdAsync(product.ManufacturerId);
            if (!manufacturer.Success || manufacturer.Data == null)
                return View("Error");
            model.Manufacturer = manufacturer.Data;

            var primaryCategory = await categoryService.GetByIdAsync(product.PrimaryCategoryId);
            if (!primaryCategory.Success || primaryCategory.Data == null)
                return View("Error");
            model.PrimaryCategory = primaryCategory.Data;
            
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
                .SetSlidingExpiration(TimeSpan.FromMinutes(1));
            
            memoryCache.Set(cacheKey, model, cacheEntryOptions);
        }

        return View("~/Views/Product/Detail.cshtml", model);
    }
}