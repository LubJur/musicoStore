using Application.DTOs;
using Application.DTOs.Category;
using Application.Services.Result;

namespace Application.Services.Interfaces
{
    public interface ICategoryService
    {
        public Task<ServiceResult<CategoryDto>> GetByIdAsync(int id);

        public Task<ServiceResult<CategoryDto>> GetCategoryWithProductsAsync(int id);

        public Task<ServiceResult<ArrayResponseDto<CategoryDto>>> GetAllAsync();

        public Task<ServiceResult<ArrayResponseDto<CategoryDto>>> GetByIdsAsync(IEnumerable<int> ids);

        public Task<ServiceResult<CategoryDto>> CreateAsync(CategoryBaseDto dDto);

        public Task<ServiceResult<object>> UpdateAsync(int id, CategoryBaseDto dto);

        public Task<ServiceResult<object>> DeleteAsync(int id);
    }
}
