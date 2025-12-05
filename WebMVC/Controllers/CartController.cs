using Application.Abstractions;
using Application.DTOs.Cart;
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
            var identityUser = await userManager.GetUserAsync(User);

            if (identityUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var allUsers = await userRepository.GetAllAsync();
            var domainUser = allUsers.FirstOrDefault(u => u.IdentityId == identityUser.Id);

            if (domainUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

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
    }
}
