using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageController(IImageService service) : BaseController
{
    [HttpGet]
    [Route("{path}")]
    public async Task<IActionResult> GetByPath(string path)
    {
        var image = await service.GetByPathAsync(path);
        return !image.Success ? FromServiceErrorResult(image) : File(image.Data!,  "image/jpg");  // if image file is not empty is checked by service
    }
    
    [HttpPost]
    [Route("{productId}")]
    public async Task<IActionResult> Store(int productId, IFormFile image)
    {
        var savedAsName = await service.SaveImageAsync(productId, image);
        return !savedAsName.Success ? FromServiceErrorResult(savedAsName) : Ok(savedAsName);
    }
}