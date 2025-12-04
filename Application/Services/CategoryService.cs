using Application.Abstractions;
using Application.DTOs;
using Application.DTOs.Category;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class CategoryService(IRepository<Category> repository) : ICategoryService
    {
        public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model != null
                ? ServiceResult<CategoryDto>.Ok(model.Adapt<CategoryDto>())
                : ServiceResult<CategoryDto>.Fail(ServiceErrorType.NotFound, "Category not found");
        }

        public async Task<ServiceResult<CategoryDto>> GetCategoryWithProductsAsync(int id)
        {
            var model = await repository.GetById(id);
            return model != null
                ? ServiceResult<CategoryDto>.Ok(model.Adapt<CategoryProductDto>())
                : ServiceResult<CategoryDto>.Fail(ServiceErrorType.NotFound, "Category not found");
        }
        
        public async Task<ServiceResult<ArrayResponseDto<CategoryDto>>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var models = await repository.AsQueryable()
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();
            return ServiceResult<ArrayResponseDto<CategoryDto>>.Ok(
                    new ArrayResponseDto<CategoryDto>(models.Adapt<List<CategoryDto>>()));
        }

        public async Task<ServiceResult<ArrayResponseDto<CategoryDto>>> GetAllAsync()
        {
            var models = await repository.GetAllAsync();
            return ServiceResult<ArrayResponseDto<CategoryDto>>.Ok(
                new ArrayResponseDto<CategoryDto>(models.Adapt<List<CategoryDto>>()));
        }

        public async Task<ServiceResult<CategoryDto>> CreateAsync(CategoryBaseDto dto)
        {
            var model = dto.Adapt<Category>();

            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return ServiceResult<CategoryDto>.Ok(entity.Adapt<CategoryDto>());
        }

        public async Task<ServiceResult<object>> UpdateAsync(int id, CategoryBaseDto dto)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Category not found");

            dto.Adapt(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }

        public async Task<ServiceResult<object>> DeleteAsync(int id)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Category not found");

            repository.Delete(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }
    }
}