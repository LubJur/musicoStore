using Application.DTOs.Product;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Product;

namespace WebMVC.Controllers.Product;

[Authorize(Roles = "Admin")]
[Route("product/create")]
public class ProductCreateController(
    IProductService productService, 
    IManufacturerService manufacturerService,
    ICategoryService categoryService,
    IImageService imageService,
    IMemoryCache memoryCache
    ) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new ProductCreateModel();
        
        var manufacturers = await manufacturerService.GetAllAsync();
        if (!manufacturers.Success || manufacturers.Data == null)
            return View("Error");
        foreach (var manufacturer in manufacturers.Data.Items)
            model.Manufacturers.Add(new SelectListItem(manufacturer.Name, manufacturer.Id.ToString()));
        
        var categories = await categoryService.GetAllAsync();
        if (!categories.Success || categories.Data == null)
            return View("Error");
        foreach (var category in categories.Data.Items)
            model.Categories.Add(new SelectListItem(category.Name, category.Id.ToString()));
        
        return View("~/Views/Product/Create.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var productDto = model.Adapt<ProductCreateUpdateDto>();
            
            var createResult = await productService.CreateAsync(productDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            if (model.InputImage != null)
            {
                var imageSaveResult = await imageService.SaveImageAsync(createResult.Data.Id, model.InputImage);
                if (!imageSaveResult.Success)
                    return View("Error");
            }
            
            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            return RedirectToAction("Product", "ProductDetail", new { id = createResult.Data.Id});
        }


        return await Index();
    }

    public IActionResult Create()
    {
        return View("~/Views/Product/Create.cshtml");
    }
}