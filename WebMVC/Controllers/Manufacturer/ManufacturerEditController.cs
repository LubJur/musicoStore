using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers.Manufacturer;

[Authorize(Roles = "Admin")]
[Route("manufacturer/edit")]
public class ManufacturerEditController(IManufacturerService manufacturerService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Index(int id)
    {
        var foundManufacturer = await manufacturerService.GetByIdAsync(id);
        if (!foundManufacturer.Success || foundManufacturer.Data == null)
            return NotFound();

        var model = foundManufacturer.Data.Adapt<ManufacturerEditViewModel>();
        
        return View("~/Views/Manufacturer/Edit.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ManufacturerEditViewModel model)
    {
        if (ModelState.IsValid)
        {
            var manufacturerDto = model.Adapt<ManufacturerBaseDto>();
            
            var createResult = await manufacturerService.UpdateAsync(model.Id, manufacturerDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            return RedirectToAction("Index", "ManufacturerList");
        }
        
        return View("~/Views/Manufacturer/Edit.cshtml", model);
    }
}