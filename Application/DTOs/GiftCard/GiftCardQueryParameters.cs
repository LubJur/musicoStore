using Application.DTOs.Pagination;

namespace Application.DTOs.GiftCard;

public class GiftCardQueryParameters : PaginationParameters
{
    public decimal? PriceReductionFrom { get; set; }
    public decimal? PriceReductionTo { get; set; }
    public bool? Used { get; set; }
    public int? UsedById { get; set; }
}