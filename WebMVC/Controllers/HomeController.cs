using Application.DTOs.Catalog;
using Application.Facades;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    public class HomeController(ICatalogFacade catalogFacade) : Controller
    {
        public async Task<IActionResult> Index([FromQuery] CatalogIndexRequest request)
        {
            var result = await catalogFacade.GetCatalogIndexAsync(request);

            if (!result.Success || result.Data == null)
            {
                return View("Error");
            }

            return View(result.Data);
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
