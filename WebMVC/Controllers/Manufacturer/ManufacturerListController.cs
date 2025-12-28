using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers.Manufacturer;

[Authorize(Roles = "Admin")]
[Route("manufacturers")]
public class ManufacturerListController(IManufacturerService manufacturerService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var allManufacturers = await manufacturerService.GetAllAsync();
        if (!allManufacturers.Success || allManufacturers.Data == null)
            return View("Error");

        var model = new ManufacturerListViewModel()
        {
            Manufacturers = allManufacturers.Data.Items
        };
        
        return View("~/Views/Manufacturer/List.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ManufacturerListViewModel model)
    {
        // HiddenFor cant send a list of manufacturers so they are fetched from db
        var allManufacturers = await manufacturerService.GetAllAsync();
        if (!allManufacturers.Success || allManufacturers.Data == null)
            return View("Error");

        if (allManufacturers.Data.Items.Select(x => x.Name).Contains(model.Name))
            ModelState.AddModelError(nameof(model.Name), "This manufacturer already exists");

        model.Manufacturers = allManufacturers.Data.Items;
        
        if (ModelState.IsValid)
        {
            var manufacturerDto = new ManufacturerDto()
            {
                Name = model.Name!, // is required in model
                Country = model.Country! // is required in model
            };

            var createResult = await manufacturerService.CreateAsync(manufacturerDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");

            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            model.Manufacturers.Add(createResult.Data);
        }
        
        return View("~/Views/Manufacturer/List.cshtml", model);
    }
}