using System.Security.Cryptography;
using Application.Abstractions;
using Application.DTOs.GiftCard;
using Application.DTOs.Pagination;
using Application.Query;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;

namespace Application.Services;

public class GiftCardService(
    IRepository<GiftCard> giftCardRepository,
    GiftCardQueryHandler queryHandler)
    : IGiftCardService
{
    public async Task<ServiceResult<object>> CreateGiftCards(CreateGiftCardDto request, int quantity)
    {
        if (quantity <= 0)
        {
            return ServiceResult<object>.Fail(ServiceErrorType.BadRequest, "Quantity must be greater than zero.");
        }

        var created = new List<GiftCard>();
        for (var i = 0; i < quantity; i++)
        {
            var giftCard = new GiftCard
            {
                CouponCode = GenerateRandomCode(12),
                ValidFrom = request.ValidFrom,
                ValidTo = request.ValidTo,
                PriceReduction = request.PriceReduction,
                Used = false
            };

            created.Add(giftCard);
        }

        created.ForEach(gc => giftCardRepository.Add(gc));
        await giftCardRepository.SaveAsync();

        return ServiceResult<object>.Ok(new { });
    }

    public async Task<ServiceResult<PagedResponse<GiftCardDto>>> GetFilteredAsync(GiftCardQueryParameters parameters)
    {
        var page = await queryHandler.ExecuteAsync(parameters);
        return ServiceResult<PagedResponse<GiftCardDto>>.Ok(page);
    }

    private static string GenerateRandomCode(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var result = new char[length];
        var buffer = new byte[length];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(buffer);
        }

        for (var i = 0; i < length; i++)
        {
            result[i] = chars[buffer[i] % chars.Length];
        }

        return new string(result);
    }
}