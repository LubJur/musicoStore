using Application.DTOs.GiftCard;
using Application.DTOs.Pagination;
using Application.Services.Result;

namespace Application.Services.Interfaces;

public interface IGiftCardService
{
    Task<ServiceResult<object>> CreateGiftCards(CreateGiftCardDto request, int quantity);

    public Task<ServiceResult<PagedResponse<GiftCardDto>>> GetFilteredAsync(GiftCardQueryParameters parameters);
}