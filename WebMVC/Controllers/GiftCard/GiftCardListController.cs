using Application.DTOs.GiftCard;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.GiftCard;

namespace WebMVC.Controllers.GiftCard;

[Authorize(Roles = "Admin")]
[Route("coupons")]
public class GiftCardListController(IGiftCardService giftCardService, IMemoryCache memoryCache) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] GiftCardQueryParameters query)
    {
        if (query.PageNumber <= 0) query.PageNumber = 1;
        if (query.PageSize <= 0) query.PageSize = 10;

        var result = await giftCardService.GetFilteredAsync(query);
        if (!result.Success || result.Data == null)
            return View("Error");

        var model = new GiftCardListViewModel
        {
            GiftCards = result.Data.Data,
            PageNumber = result.Data.PageNumber,
            PageSize = result.Data.PageSize,
            TotalRecords = result.Data.TotalRecords,
            Query = query
        };

        return View("~/Views/GiftCard/List.cshtml", model);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View("~/Views/GiftCard/Create.cshtml", new CreateGiftCardViewModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateGiftCardViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/GiftCard/Create.cshtml", model);

        var dto = new CreateGiftCardDto
        {
            ValidFrom = model.ValidFrom,
            ValidTo = model.ValidTo,
            PriceReduction = model.PriceReduction
        };

        var result = await giftCardService.CreateGiftCards(dto, model.Quantity);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create coupons");
            return View("~/Views/GiftCard/Create.cshtml", model);
        }

        if (memoryCache.TryGetValue("giftCardsCancellationToken", out CancellationTokenSource? ct))
        {
            await ct!.CancelAsync();
            memoryCache.Remove("giftCardsCancellationToken");
        }

        return RedirectToAction(nameof(Index));
    }
}