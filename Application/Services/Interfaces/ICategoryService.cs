using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface ICategoryService
    {
        public Task<CategoryDto?> GetByIdAsync(int id);

        public Task<List<CategoryDto>> GetAllAsync();

        public Task<CategoryDto?> CreateAsync(CategoryDto dDto);

        public Task<bool> UpdateAsync(int id, CategoryDto dto);

        public Task<bool> DeleteAsync(int id);
    }
}
