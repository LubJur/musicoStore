using Application.DTOs;
using Application.DTOs.Pagination;
using Application.DTOs.Product;
using Application.Services.Result;

namespace Application.Services.Interfaces
{
    public interface IProductService
    {
        public Task<ServiceResult<ProductDto>> GetByIdAsync(int id);

        public Task<ServiceResult<ArrayResponseDto<ProductDto>>> GetAllAsync();

        public Task<ServiceResult<PagedResponse<ProductDto>>> GetFilteredAsync(ProductQueryParameters parameters);

        public Task<ServiceResult<ProductDto>> CreateAsync(ProductCreateUpdateDto dDto);

        public Task<ServiceResult<object>> UpdateAsync(int id, ProductCreateUpdateDto updatedProduct);

        public Task<ServiceResult<object>> DeleteAsync(int id);
    }
}