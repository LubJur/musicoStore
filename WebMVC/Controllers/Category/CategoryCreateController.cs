using Application.DTOs.Category;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Category;

namespace WebMVC.Controllers.Category;

[Route("category/create")]
public class CategoryCreateController(ICategoryService categoryService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new CategoryCreateViewModel();
        
        return View("~/Views/Category/Create.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateViewModel model)
    {
        var allCategories = await categoryService.GetAllAsync();
        if (!allCategories.Success || allCategories.Data == null)
            return View("Error");

        if (allCategories.Data.Items.Select(x => x.Name).Contains(model.Name))
            ModelState.AddModelError(nameof(model.Name), "This category already exists");
        
        if (ModelState.IsValid)
        {
            var categoryDto = model.Adapt<CategoryBaseDto>();
            
            var createResult = await categoryService.CreateAsync(categoryDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            return RedirectToAction("Index", "Home");
        }

        return View("~/Views/Category/Create.cshtml", model);
    }
}