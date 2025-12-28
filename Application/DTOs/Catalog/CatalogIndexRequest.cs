using Application.DTOs.Pagination;

namespace Application.DTOs.Catalog
{
    public class CatalogIndexRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;

        public string? SearchString { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public int[]? SelectedCategoryIds { get; set; }
        public int[]? SelectedManufacturerIds { get; set; }

        public string? SortBy { get; set; }
        public SortDirection SortOrder { get; set; } = SortDirection.Asc;
    }
}
