using Application.DTOs;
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
            var cart = await cartService.GetByUserId(userId);
            if (cart == null)
                return NotFound();

            return Ok(cart);
        }

        [HttpPost]
        [Route("{userId}/order")]
        public async Task<IActionResult> CreateOrderFromCart(int userId, CreateOrderRequestDto model)
        {
            var result = await cartService.CreateOrderFromCart(userId, model);
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }

        [HttpPost("{userId}/cart/add")]
        public async Task<IActionResult> AddProductToCart(int userId, AddToCartRequestDto model)
        {
            var result = await cartService.AddProductToCart(userId, model);
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }
    }
}