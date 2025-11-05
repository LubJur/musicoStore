using Application.DTOs.Cart;
using Application.DTOs.Order;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController(ICartService cartService) : BaseController
    {
        [HttpGet]
        [Route("{userId}")]
        public async Task<IActionResult> GetById(int userId)
        {
            var result = await cartService.GetByUserId(userId);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpPost]
        [Route("{userId}/order")]
        public async Task<IActionResult> CreateOrderFromCart(int userId, CreateOrderRequestDto model)
        {
            var result = await cartService.CreateOrderFromCart(userId, model);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpPost("{userId}/cart/add")]
        public async Task<IActionResult> AddProductToCart(int userId, AddToCartRequestDto model)
        {
            var result = await cartService.AddProductToCart(userId, model);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpPut("{userId}/cart/{itemId}/quantity")]
        public async Task<IActionResult> ChangeProductQuantityInCart(int userId, int itemId,
            [FromQuery] int newQuantity)
        {
            var result = await cartService.ChangeProductQuantityInCart(userId, itemId, newQuantity);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpDelete("{userId}/cart/{itemId}/remove")]
        public async Task<IActionResult> RemoveProductFromCart(int userId, int itemId)
        {
            var result = await cartService.RemoveProductFromCart(userId, itemId);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : NoContent();
        }
    }
}