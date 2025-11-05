using Application.DTOs.Order;
using Application.Services.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IOrderService orderService) : BaseController
    {
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await orderService.GetById(id);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpGet]
        [Route("fetchAll")]
        public async Task<IActionResult> Fetch([FromQuery] OrderQueryParameters queryParameters)
        {
            var result = await orderService.Fetch(queryParameters);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }

        [HttpPut]
        [Route("{id}/status")]
        public async Task<IActionResult> ChangeOrderStatus(int id, [FromQuery] OrderStatus orderStatus)
        {
            var result = await orderService.ChangeOrderStatus(id, orderStatus);
            return !result.Success 
                ? FromServiceErrorResult(result) 
                : Ok(result.Data);
        }
    }
}