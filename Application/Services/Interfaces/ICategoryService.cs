using Application.DTOs.Category;

namespace Application.Services.Interfaces
{
    public interface ICategoryService
    {
        public Task<CategoryDto?> GetByIdAsync(int id);

        public Task<List<CategoryDto>> GetAllAsync();

        public Task<CategoryDto?> CreateAsync(CategoryBaseDto dDto);

        public Task<bool> UpdateAsync(int id, CategoryBaseDto dto);

        public Task<bool> DeleteAsync(int id);
    }
}
