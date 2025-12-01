using Application.Abstractions;
using Application.DTOs;
using Application.DTOs.Pagination;
using Application.DTOs.Product;
using Application.Query;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Mapster;

namespace Application.Services
{
    public class ProductService(IRepository<Product> productRepository, IRepository<Category> categoryRepository, ProductQueryHandler queryHandler) : IProductService
    {
        public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id)
        {
            var model = await productRepository.GetById(id);
            return model != null
                ? ServiceResult<ProductDto>.Ok(model.Adapt<ProductDto>())
                : ServiceResult<ProductDto>.Fail(ServiceErrorType.NotFound, "Product not found");
        }

        public async Task<ServiceResult<PagedResponse<ProductDto>>> GetFilteredAsync(ProductQueryParameters parameters)
        {
            var page = await queryHandler.ExecuteAsync(parameters);
            return ServiceResult<PagedResponse<ProductDto>>.Ok(page);
        }

        public async Task<ServiceResult<ArrayResponseDto<ProductDto>>> GetAllAsync()
        {
            var models = await productRepository.GetAllAsync();
            return ServiceResult<ArrayResponseDto<ProductDto>>.Ok(
                new ArrayResponseDto<ProductDto>(models.Adapt<List<ProductDto>>()));
        }

        public async Task<ServiceResult<ProductDto>> CreateAsync(ProductCreateUpdateDto dto)
        {
            var model = dto.Adapt<Product>();

            ICollection<Category> categories = new List<Category>();
            foreach (var categoryId in dto.CategoriesIds)
            {
                var category = await categoryRepository.GetById(categoryId);
                if (category != null)
                    categories.Add(category);
            }

            model.Categories = categories;
            
            var entity = await productRepository.Add(model);
            await productRepository.SaveAsync();

            return ServiceResult<ProductDto>.Ok(entity.Adapt<ProductDto>());
        }

        public async Task<ServiceResult<object>> UpdateAsync(int id, ProductCreateUpdateDto dto)
        {
            var found = await productRepository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Product not found");

            dto.Adapt(found);
            foreach (var categoryId in dto.CategoriesIds)
            {
                var category = await categoryRepository.GetById(categoryId);
                if (category != null)
                    found.Categories.Add(category);
            }
            
            await productRepository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }

        public async Task<ServiceResult<object>> DeleteAsync(int id)
        {
            var found = await productRepository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Product not found");

            productRepository.Delete(found);
            await productRepository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }
    }
}