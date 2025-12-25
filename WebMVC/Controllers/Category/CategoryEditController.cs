using Application.DTOs.Category;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Category;

namespace WebMVC.Controllers.Category;

[Route("category/edit")]
public class CategoryEditController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Index(int id)
    {
        var foundCategory = await categoryService.GetByIdAsync(id);
        if (!foundCategory.Success || foundCategory.Data == null)
            return NotFound();

        var model = foundCategory.Data.Adapt<CategoryEditViewModel>();
        
        return View("~/Views/Category/Edit.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryEditViewModel model)
    {
        var allCategories = await categoryService.GetAllAsync();
        if (!allCategories.Success || allCategories.Data == null)
            return View("Error");

        if (allCategories.Data.Items.Select(x => x.Name).Contains(model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "This category already exists");
        }

        if (ModelState.IsValid)
        {
            var categoryDto = model.Adapt<CategoryBaseDto>();
            
            var createResult = await categoryService.UpdateAsync(model.Id, categoryDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            return RedirectToAction("Index", "Home");
        }
        
        return View("~/Views/Category/Edit.cshtml", model);
    }
}