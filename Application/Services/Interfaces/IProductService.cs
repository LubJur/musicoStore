using Application.DTOs.Pagination;
using Application.DTOs.Product;
using Application.Services.Result;

namespace Application.Services.Interfaces
{
    public interface IProductService
    {
        public Task<ProductDto?> GetByIdAsync(int id);

        public Task<List<ProductDto>> GetAllAsync();

        public Task<ServiceResult<PagedResponse<ProductDto>>> GetFilteredAsync(ProductQueryParameters parameters);

        public Task<ProductDto?> CreateAsync(ProductDto dDto);

        public Task<bool> UpdateAsync(int id, ProductDto dto);

        public Task<bool> DeleteAsync(int id);
    }
}
