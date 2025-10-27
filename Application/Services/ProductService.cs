using Application.Abstractions;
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
    public class ProductService(IRepository<Product> repository) : IProductService
    {
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var model = await repository.GetById(id);
            return model?.Adapt<ProductDto>();
        }

        public async Task<ServiceResult<PagedResponse<ProductDto>>> GetFilteredAsync(ProductQueryParameters parameters)
        {
            var queryBuilder = new ProductQueryBuilder(repository.AsQueryable());

            var filteredQuery = queryBuilder.ApplyFilters(parameters);
            var sortedQuery = ProductQueryBuilder.ApplySorting(filteredQuery, parameters.SortBy, parameters.SortOrder);

            var totalCount = await sortedQuery.CountAsync();
            var pagedQuery = ProductQueryBuilder.ApplyPagination(sortedQuery, parameters.PageNumber, parameters.PageSize);
            var items = await pagedQuery.ProjectToType<ProductDto>().ToListAsync();

            return ServiceResult<PagedResponse<ProductDto>>.Ok(
                new PagedResponse<ProductDto>(items, totalCount, parameters.PageNumber, parameters.PageSize));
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


        private static long ToCents(decimal price)
        {
            return (long) decimal.Round(price * 100m);
        }

        private static decimal FromCents(long cents)
        {
            return cents / 100m;
        }
    }
}
