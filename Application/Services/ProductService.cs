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
    public class ProductService(IRepository<Product> repository, ProductQueryHandler queryHandler) : IProductService
    {
        public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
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
            var models = await repository.GetAllAsync();
            return ServiceResult<ArrayResponseDto<ProductDto>>.Ok(
                new ArrayResponseDto<ProductDto>(models.Adapt<List<ProductDto>>()));
        }

        public async Task<ServiceResult<ProductDto>> CreateAsync(ProductCreateUpdateDto dto)
        {
            var model = dto.Adapt<Product>();

            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return ServiceResult<ProductDto>.Ok(entity.Entity.Adapt<ProductDto>());
        }

        public async Task<ServiceResult<object>> UpdateAsync(int id, ProductCreateUpdateDto dto)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Product not found");

            dto.Adapt(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }

        public async Task<ServiceResult<object>> DeleteAsync(int id)
        {
            var found = await repository.GetById(id);
            if (found == null)
                return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Product not found");

            repository.Delete(found);
            await repository.SaveAsync();

            return ServiceResult<object>.Ok(new { });
        }
    }
}