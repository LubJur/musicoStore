using Application.DTOs;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(new OrderDto());
        }

        [HttpGet]
        [Route("fetchAll")]
        public async Task<IActionResult> Fetch([FromQuery] OrderQueryParameters queryParameters)
        {
            var response = new PagedResponse<OrderDto>([new OrderDto(), new OrderDto()], 2, 0, 2);

            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/status")]
        public async Task<IActionResult> ChangeOrderStatus(int id, [FromQuery] OrderStatus orderStatus)
        {
            return Ok(new OrderDto
            {
                OrderStatus = orderStatus
            });
        }
    }
}