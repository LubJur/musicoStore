using Application.DTOs.Order;
using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    [Authorize]
    public class OrdersController(
        IOrderService orderService,
        IUserService userService,
        UserManager<LocalIdentityUser> userManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] OrderQueryParameters queryParams)
        {
            if (queryParams.PageNumber <= 0) queryParams.PageNumber = 1;
            if (queryParams.PageSize <= 0) queryParams.PageSize = 10;

            if (!User.IsInRole("Admin"))
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null) return RedirectToAction("Login", "Account");

                queryParams.UserId = userId.Value;
            }

            var result = await orderService.Fetch(queryParams);

            if (result.Success)
            {
                return View(result.Data?.Data);
            }

            TempData["Error"] = result.ErrorMessage;
            return View(new List<OrderDto>());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus orderStatus)
        {
            var result = await orderService.ChangeOrderStatus(orderId, orderStatus);

            if (result.Success)
                TempData["Success"] = $"Order #{orderId} updated to {orderStatus}.";
            else
                TempData["Error"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }

        private async Task<int?> GetCurrentUserIdAsync()
        {
            var identityUser = await userManager.GetUserAsync(User);
            if (identityUser == null) return null;

            var result = await userService.GetByIdentityIdAsync(identityUser.Id);

            if (result.Success)
            {
                return result.Data?.Id;
            }

            return null;
        }
    }
}
