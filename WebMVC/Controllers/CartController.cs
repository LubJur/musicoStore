using Application.DTOs.Cart;
using Application.DTOs.Order;
using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers;

[Authorize]
public class CartController(
    ICartService cartService,
    UserManager<LocalIdentityUser> userManager,
    IUserService userService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, string? returnUrl = null)
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var request = new AddToCartRequestDto
        {
            ProductId = productId,
            Quantity = 1
        };

        var result = await cartService.AddProductToCart(userId.Value, request);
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
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var result = await cartService.GetByUserId(userId.Value);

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
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var result = await cartService.ChangeProductQuantityInCart(userId.Value, itemId, currentQuantity + 1);

        if (!result.Success) TempData["Error"] = result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DecreaseQuantity(int itemId, int currentQuantity)
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        if (currentQuantity <= 1)
        {
            return await RemoveItem(itemId);
        }

        var result = await cartService.ChangeProductQuantityInCart(userId.Value, itemId, currentQuantity - 1);

        if (!result.Success) TempData["Error"] = result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RemoveItem(int itemId)
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var result = await cartService.RemoveProductFromCart(userId.Value, itemId);

        if (result.Success)
            TempData["Success"] = "Item removed from cart.";
        else
            TempData["Error"] = result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AddCoupon(string giftCardCode)
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var result = await cartService.AddGiftCardToCart(userId.Value, giftCardCode);
        if (result.Success)
        {
            TempData["Success"] = "Coupon added to cart successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RemoveCoupon()
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var result = await cartService.RemoveGiftCardFromCart(userId.Value);

        if (result.Success)
            TempData["Success"] = "Coupon removed from cart.";
        else
            TempData["Error"] = result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Checkout()
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return RedirectToAction("Login", "Account");

        var cartResult = await cartService.GetByUserId(userId.Value);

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

        var result = await cartService.CreateOrderFromCart(userId.Value, orderRequest);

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
