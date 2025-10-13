namespace Application.DTOs.Pagination;

public class PaginationParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }

    public string? SortBy { get; set; }

    public SortDirection SortOrder { get; set; } = SortDirection.Asc;
}

public enum SortDirection
{
    Asc,
    Desc
}