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
[Route("product/edit")]
public class ProductEditController(
    IProductService productService, 
    IManufacturerService manufacturerService,
    ICategoryService categoryService,
    IImageService imageService,
    IMemoryCache memoryCache
    ) : Controller
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Index(int id)
    {
        var foundProduct = await productService.GetByIdAsync(id);
        if (!foundProduct.Success || foundProduct.Data == null)
            return View("Error");
        var product = foundProduct.Data;
        var model = product.Adapt<ProductEditModel>();

        var manufacturers = await manufacturerService.GetAllAsync();
        if (!manufacturers.Success || manufacturers.Data == null)
            return View("Error");
        foreach (var manufacturer in manufacturers.Data.Items)
            model.Manufacturers.Add(new SelectListItem(manufacturer.Name, manufacturer.Id.ToString()));
        
        var categories = await categoryService.GetAllAsync();
        if (!categories.Success || categories.Data == null)
            return View("Error");
        
        var modelCategories = new List<SelectListItem>();
        foreach (var category in categories.Data.Items)
        {
            var selected = foundProduct.Data.Categories.Any(x => x.Id == category.Id);
            modelCategories.Add(new SelectListItem(category.Name, category.Id.ToString(), selected: selected));
        }
        model.Categories = modelCategories;
        
        model.ManufacturerId = product.ManufacturerId.ToString();
        model.PrimaryCategoryId = product.PrimaryCategoryId.ToString();
        
        return View("~/Views/Product/Edit.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductEditModel model)
    {
        if (ModelState.IsValid)
        {
            model.CategoriesIds ??= [];
            if (model.InputImage != null)
            {
                var imageSaveResult = await imageService.SaveImageAsync(model.Id, model.InputImage);
                if (!imageSaveResult.Success)
                    return View("Error");
            }
            
            var updateDto = model.Adapt<ProductCreateUpdateDto>();
            
            var updateResult = await productService.UpdateAsync(model.Id, updateDto);
            if (!updateResult.Success)
                return View("Error");
            
            memoryCache.Remove($"productDetail_{model.Id}");
            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }

            return RedirectToAction("Product", "ProductDetail", new { id = model.Id });
        }

        return RedirectToAction("Index", new { id = model.Id });
    }

    public IActionResult Edit()
    {
        return View("~/Views/Product/Edit.cshtml");
    }
}