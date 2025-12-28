using Application.DTOs.Catalog;
using Application.DTOs.Product;
using Application.Services.Interfaces;
using Application.Services.Result;

namespace Application.Facades
{
    public class CatalogFacade(
        IProductService productService,
        ICategoryService categoryService,
        IManufacturerService manufacturerService) : ICatalogFacade
    {
        public async Task<ServiceResult<CatalogDto>> GetCatalogIndexAsync(CatalogIndexRequest request)
        {
            var categoriesTask = categoryService.GetAllAsync();
            var manufacturersTask = manufacturerService.GetAllAsync();

            await Task.WhenAll(categoriesTask, manufacturersTask);

            var categories = categoriesTask.Result.Success && categoriesTask.Result.Data != null
                ? categoriesTask.Result.Data.Items : [];
            var manufacturers = manufacturersTask.Result.Success && manufacturersTask.Result.Data != null
                ? manufacturersTask.Result.Data.Items : [];

            var queryParams = new ProductQueryParameters
            {
                PageNumber = request.Page,
                PageSize = request.PageSize,

                SearchTerm = request.SearchString,

                PriceCentsMin = request.MinPrice.HasValue ? (long)(request.MinPrice.Value * 100) : null,
                PriceCentsMax = request.MaxPrice.HasValue ? (long)(request.MaxPrice.Value * 100) : null,

                CategoriesIds = request.SelectedCategoryIds ?? [],

                Manufacturers = [.. manufacturers
                    .Where(m => request.SelectedManufacturerIds != null && request.SelectedManufacturerIds.Contains(m.Id))
                    .Select(m => m.Name)],

                SortBy = request.SortBy,
                SortOrder = request.SortOrder
            };

            var pagedResult = await productService.GetFilteredAsync(queryParams);

            if (!pagedResult.Success || pagedResult.Data == null)
            {
                return ServiceResult<CatalogDto>.Fail(ServiceErrorType.InternalError, "Failed to fetch products");
            }

            return ServiceResult<CatalogDto>.Ok(new CatalogDto
            {
                Products = [.. pagedResult.Data.Data],
                AvailableCategories = categories,
                AvailableManufacturers = manufacturers,

                SearchString = request.SearchString,
                MinPrice = request.MinPrice,
                MaxPrice = request.MaxPrice,
                SelectedCategoryIds = request.SelectedCategoryIds,
                SelectedManufacturerIds = request.SelectedManufacturerIds,

                CurrentPage = request.Page,
                TotalPages = pagedResult.Data.TotalPages,
                TotalRecords = pagedResult.Data.TotalRecords,

                SortBy = request.SortBy,
                SortOrder = request.SortOrder
            });
        }
    }
}