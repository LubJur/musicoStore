using Application.Abstractions;
using Application.DTOs.Order;
using Application.DTOs.Pagination;
using Application.DTOs.Product;
using Application.Query;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductService(IRepository<Product> repository, ProductQueryHandler queryHandler) : IProductService
    {
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model?.Adapt<ProductDto>();
        }

        public async Task<ServiceResult<PagedResponse<ProductDto>>> GetFilteredAsync(ProductQueryParameters parameters)
        {
            var page = await queryHandler.ExecuteAsync(parameters);
            return ServiceResult<PagedResponse<ProductDto>>.Ok(page);
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var models = await repository.GetAllAsync();
            return models.Adapt<List<ProductDto>>();
        }

        public async Task<ProductDto?> CreateAsync(ProductDto dto)
        {
            var model = dto.Adapt<Product>();


            var entity = await repository.Add(model);
            await repository.SaveAsync();

            return entity.Entity.Adapt<ProductDto>();
        }

        public async Task<bool> UpdateAsync(int id, ProductDto dto)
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
