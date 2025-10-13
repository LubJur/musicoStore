using Application.DTOs.Pagination;
using Domain.Enums;

namespace Application.DTOs.Order;

public class OrderQueryParameters : PaginationParameters
{
    public int? UserId { get; set; }

    public OrderStatus? Status { get; set; }

    public decimal? PriceMin { get; set; }

    public decimal? PriceMax { get; set; }

    public int? ItemsMin { get; set; }

    public int? ItemsMax { get; set; }
    
    public DateTime? CreatedAfter { get; set; }
    
    public DateTime? CreatedBefore { get; set; }
}