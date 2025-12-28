using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers.Manufacturer;

[Route("manufacturer/create")]
public class ManufacturerCreateController(IManufacturerService manufacturerService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new ManufacturerCreateViewModel();
        
        return View("~/Views/Manufacturer/Create.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ManufacturerCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            var manufacturerDto = model.Adapt<ManufacturerBaseDto>();
            
            var createResult = await manufacturerService.CreateAsync(manufacturerDto);
            if (!createResult.Success || createResult.Data == null)
                return View("Error");
            
            if (memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? catalogCt))
            {
                await catalogCt!.CancelAsync();
                memoryCache.Remove("catalogCancellationToken");
            }
            
            return RedirectToAction("Index", "Home");
        }

        return View("~/Views/Manufacturer/Create.cshtml", model);
    }
}