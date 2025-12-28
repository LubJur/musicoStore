using Application.DTOs.Category;
using Application.DTOs.Manufacturer;
using Application.DTOs.Pagination;
using Application.DTOs.Product;

namespace Application.DTOs.Catalog
{
    public class CatalogDto
    {
        public IEnumerable<ProductDto> Products { get; set; } = [];
        public IEnumerable<CategoryDto> AvailableCategories { get; set; } = [];
        public IEnumerable<ManufacturerDto> AvailableManufacturers { get; set; } = [];

        public string? SearchString { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int[]? SelectedCategoryIds { get; set; }
        public int[]? SelectedManufacturerIds { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public string? SortBy { get; set; }
        public SortDirection SortOrder { get; set; }
    }
}
