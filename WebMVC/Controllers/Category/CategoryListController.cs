using Application.DTOs.Category;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Category;

namespace WebMVC.Controllers.Category;

[Authorize(Roles = "Admin")]
[Route("categories")]
public class CategoryListController(ICategoryService categoryService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var allCategories = await categoryService.GetAllAsync();
        if (!allCategories.Success || allCategories.Data == null)
            return View("Error");

        var model = new CategoryListViewModel()
        {
            Categories = allCategories.Data.Items
        };
        
        return View("~/Views/Category/List.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryListViewModel model)
    {
        // HiddenFor cant send a list of categories so they are fetched from db
        var allCategories = await categoryService.GetAllAsync();
        if (!allCategories.Success || allCategories.Data == null)
            return View("Error");

        if (allCategories.Data.Items.Select(x => x.Name).Contains(model.Name))
            ModelState.AddModelError(nameof(model.Name), "This category already exists");

        model.Categories = allCategories.Data.Items;
        
        if (ModelState.IsValid)
        {
            var categoryDto = new CategoryDto()
            {
                Name = model.Name! // is required in model
            };

            var createResult = await categoryService.CreateAsync(categoryDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");

            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            model.Categories.Add(createResult.Data);
        }
        
        return View("~/Views/Category/List.cshtml", model);
    }
}