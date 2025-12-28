using Application.DTOs.Catalog;
using Application.Facades;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    public class HomeController(ICatalogFacade catalogFacade, IMemoryCache memoryCache) : Controller
    {
        public async Task<IActionResult> Index([FromQuery] CatalogIndexRequest request)
        {
            if (!memoryCache.TryGetValue("catalogCancellationToken", out CancellationTokenSource? cancellationTokenSource))
            {
                cancellationTokenSource = new CancellationTokenSource();
                
                memoryCache.Set(
                    "catalogCancellationToken",
                    cancellationTokenSource);
            }

            var serializedRequest = JsonSerializer.Serialize(request);
            if (!memoryCache.TryGetValue(serializedRequest, out CatalogDto? model))
            {
                var result = await catalogFacade.GetCatalogIndexAsync(request);
                if (!result.Success || result.Data == null)
                {
                    return View("Error");
                }
                
                model = result.Data;

                memoryCache.Set(serializedRequest, model, new CancellationChangeToken(cancellationTokenSource!.Token));
            }
            
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
