using Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        [HttpGet]
        [Route("{userId}")]
        public async Task<IActionResult> GetById(int userId)
        {
            return Ok(new CartDto());
        }

        [HttpPost]
        [Route("{userId}/order")]
        public async Task<IActionResult> CreateOrderFromCart(int userId, CreateOrderRequestDto model)
        {
            return Created();
        }
    }
}