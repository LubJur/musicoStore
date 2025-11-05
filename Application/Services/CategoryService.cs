using Application.Abstractions;
using Application.DTOs.Category;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class CategoryService(IRepository<Category> repository) : ICategoryService
    {
        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model?.Adapt<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var models = await repository.GetAllAsync();
            return models.Adapt<List<CategoryDto>>();
        }

        public async Task<CategoryDto?> CreateAsync(CategoryBaseDto dto)
        {
            var model = dto.Adapt<Category>();

            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return entity.Entity.Adapt<CategoryDto>();
        }

        public async Task<bool> UpdateAsync(int id, CategoryBaseDto dto)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return false;

            dto.Adapt(found);
            await repository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return false;

            repository.Delete(found);
            await repository.SaveAsync();

            return true;
        }
    }
}
