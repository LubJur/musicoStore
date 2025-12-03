using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageController(IImageService imageService) : BaseController
{
    [HttpGet]
    [Route("{path}")]
    public async Task<IActionResult> GetByPath(string path)
    {
        var imageType = path.Split('.').Last();
        
        var image = await imageService.GetByPathAsync(path);
        return !image.Success ? FromServiceErrorResult(image) : File(image.Data!, "image/" + imageType);  // if image file is not empty is checked by service
    }
    
    [HttpPost]
    [Route("{productId}")]
    public async Task<IActionResult> Store(int productId, IFormFile image)
    {
        var savedAsName = await imageService.SaveImageAsync(productId, image);
        return !savedAsName.Success ? FromServiceErrorResult(savedAsName) : Ok(savedAsName.Data);
    }
}