using Application.DTOs.Category;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Category;

namespace WebMVC.Controllers.Category;

[Route("category")]
public class CategoryCreateController(ICategoryService categoryService) : Controller
{
    [Route("create")]
    [HttpGet]
    public IActionResult Index()
    {
        var model = new CategoryNameViewModel();
        
        return View("~/Views/Category/Create.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryNameViewModel model)
    {
        var allCategories = await categoryService.GetAllAsync();
        if (!allCategories.Success || allCategories.Data == null)
        {
            return View("Error");
        }

        if (allCategories.Data.Items.Select(x => x.Name).Contains(model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "This category already exists");
        }
        
        if (ModelState.IsValid)
        {
            var categoryDto = model.Adapt<CategoryBaseDto>();
            
            var createResult = await categoryService.CreateAsync(categoryDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            return RedirectToAction("Index", "Home");
        }

        return View("~/Views/Category/Create.cshtml", model);
    }
}