namespace Application.DTOs;

public class ProductQueryParameters : PaginationParameters
{
    public string? Sku { get; set; }
    
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public long? PriceCentsMin { get; set; }
    public long? PriceCentsMax { get; set; }
    
    public int? StockMin { get; set; }
    public int? StockMax { get; set; }
    
    public int[]? ManufacturerIds { get; set; }
    public int[]? CategoryIds { get; set; }
}