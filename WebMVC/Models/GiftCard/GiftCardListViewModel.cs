using Application.DTOs.GiftCard;

namespace WebMVC.Models.GiftCard;

public class GiftCardListViewModel
{
    public IEnumerable<GiftCardDto> GiftCards { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public GiftCardQueryParameters? Query { get; set; }
}

