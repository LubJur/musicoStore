using Application.Abstractions;
using Application.DTOs.Category;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _repository;

        public CategoryService(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var model = await _repository.GetById(id);
            return model?.Adapt<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var models = await _repository.GetAllAsync();
            return models.Adapt<List<CategoryDto>>();
        }

        public async Task<CategoryDto?> CreateAsync(CategoryBaseDto dto)
        {
            var model = dto.Adapt<Category>();

            var entity = await _repository.Add(model);
            await _repository.SaveAsync();

            return entity.Entity.Adapt<CategoryDto>();
        }

        public async Task<bool> UpdateAsync(int id, CategoryBaseDto dto)
        {
            var found = await _repository.GetById(id);
            if (found == null)
                return false;

            dto.Adapt(found);
            await _repository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var found = await _repository.GetById(id);
            if (found == null)
                return false;

            _repository.Delete(found);
            await _repository.SaveAsync();

            return true;
        }
    }
}
