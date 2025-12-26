using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers.Manufacturer;

[Route("manufacturer/edit")]
public class ManufacturerEditController(IManufacturerService manufacturerService) : Controller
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
            
            return RedirectToAction("Index", "Home");
        }
        
        return View("~/Views/Manufacturer/Edit.cshtml", model);
    }
}