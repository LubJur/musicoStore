using Application.Abstractions;
using Application.DTOs.Cart;
using Application.DTOs.Order;
using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    [Authorize]
    public class CartController(
        ICartService cartService,
        UserManager<LocalIdentityUser> userManager,
        IRepository<User> userRepository) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, string? returnUrl = null)
        {
            // If I use GetDomainUserAsync() here it stops working for some reason
            var identityUser = await userManager.GetUserAsync(User);

            if (identityUser == null)
            {
                TempData["Error"] = "Please log in.";
                return RedirectToAction("Login", "Account");
            }

            var allUsers = await userRepository.GetAllAsync();
            var domainUser = allUsers.FirstOrDefault(u => u.IdentityId == identityUser.Id);

            if (domainUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var request = new AddToCartRequestDto
            {
                ProductId = productId,
                Quantity = 1
            };

            var result = await cartService.AddProductToCart(domainUser.Id, request);
            if (result.Success)
            {
                TempData["Success"] = "Product added to cart successfully!";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage;
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Catalog");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var domainUser = await GetDomainUserAsync();
            if (domainUser == null) return RedirectToAction("Login", "Account");

            var result = await cartService.GetByUserId(domainUser.Id);

            if (result.Success)
            {
                return View(result.Data);
            }
            else
            {
                TempData["Error"] = result.ErrorMessage ?? "Could not retrieve cart.";
                return View(new CartDto());
            }
        }

        [HttpPost]
        public async Task<IActionResult> IncreaseQuantity(int itemId, int currentQuantity)
        {
            var user = await GetDomainUserAsync();
            if (user == null) return RedirectToAction("Login", "Account");

            var result = await cartService.ChangeProductQuantityInCart(user.Id, itemId, currentQuantity + 1);

            if (!result.Success) TempData["Error"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DecreaseQuantity(int itemId, int currentQuantity)
        {
            var user = await GetDomainUserAsync();
            if (user == null) return RedirectToAction("Login", "Account");

            if (currentQuantity <= 1)
            {
                return await RemoveItem(itemId);
            }

            var result = await cartService.ChangeProductQuantityInCart(user.Id, itemId, currentQuantity - 1);

            if (!result.Success) TempData["Error"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            var user = await GetDomainUserAsync();
            if (user == null) return RedirectToAction("Login", "Account");

            var result = await cartService.RemoveProductFromCart(user.Id, itemId);

            if (result.Success)
                TempData["Success"] = "Item removed from cart.";
            else
                TempData["Error"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var user = await GetDomainUserAsync();
            if (user == null) return RedirectToAction("Login", "Account");

            var cartResult = await cartService.GetByUserId(user.Id);

            if (!cartResult.Success
                || cartResult.Data == null
                || cartResult.Data.Items == null
                || !cartResult.Data.Items.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction(nameof(Index));
            }

            var orderRequest = new CreateOrderRequestDto
            {
                ItemIds = [.. cartResult.Data.Items.Select(i => i.Id)]
            };

            var result = await cartService.CreateOrderFromCart(user.Id, orderRequest);

            if (result.Success)
            {
                TempData["Success"] = "Order placed successfully!";
                return RedirectToAction("Index", "Orders");
            }
            else
            {
                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<User?> GetDomainUserAsync()
        {
            var identityUser = await userManager.GetUserAsync(User);
            if (identityUser == null) return null;

            var allUsers = await userRepository.GetAllAsync();
            return allUsers.FirstOrDefault(u => u.IdentityId == identityUser.Id);
        }
    }
}
