using Application.DTOs.Cart;
using Application.DTOs.GiftCard;
using Application.DTOs.Order;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GiftCardController(IGiftCardService giftCardService) : BaseController
{
    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> CreateGiftCards(CreateGiftCardDto request, [FromQuery] int quantity)
    {
        var result = await giftCardService.CreateGiftCards(request, quantity);
        return !result.Success 
            ? FromServiceErrorResult(result) 
            : Ok(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> GetFiltered([FromQuery] GiftCardQueryParameters queryParameters)
    {
        var result = await giftCardService.GetFilteredAsync(queryParameters);
        return !result.Success 
            ? FromServiceErrorResult(result) 
            : Ok(result.Data);
    }
}