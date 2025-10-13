using Application.DTOs.Pagination;
using Domain.Models;

namespace Application.DTOs.Product;

public class ProductQueryParameters : PaginationParameters
{
    public string? Sku { get; set; }
    
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public long? PriceCentsMin { get; set; }
    public long? PriceCentsMax { get; set; }
    
    public int? StockMin { get; set; }
    public int? StockMax { get; set; }

    public string[] Manufacturers { get; set; } = [];
    public string[] Categories { get; set; } = [];
}