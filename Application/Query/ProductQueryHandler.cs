using Application.Abstractions;
using Application.DTOs.Pagination;
using Application.DTOs.Product;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Application.Query;

public class ProductQueryHandler(IRepository<Product> productRepository)
{
    public async Task<PagedResponse<ProductDto>> ExecuteAsync(ProductQueryParameters parameters)
    {
        IQueryable<Product> query = productRepository.AsQueryable()
            .Include(x => x.Manufacturer)
            .Include(x => x.Categories);

        var filteredQuery = ApplyFilters(query, parameters);
        var sortedQuery = ApplySorting(filteredQuery, parameters.SortBy, parameters.SortOrder);

        var totalCount = await sortedQuery.CountAsync();
        var pagedQuery = ApplyPagination(sortedQuery, parameters.PageNumber, parameters.PageSize);
        var items = await pagedQuery.ProjectToType<ProductDto>().ToListAsync();

        return new PagedResponse<ProductDto>(items, totalCount, parameters.PageNumber, parameters.PageSize);
    }

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var term = parameters.SearchTerm.Trim().ToLower();

            query = query.Where(p =>
                p.Name.ToLower().Contains(term)
                || (p.Manufacturer != null && p.Manufacturer.Name.ToLower().Contains(term))
                || p.Categories.Any(c => c.Name.ToLower().Contains(term))
            );
        }

        if (parameters.Sku != null)
            query = query.Where(p => p.Sku.Contains(parameters.Sku));

        if (parameters.Name != null)
            query = query.Where(p => p.Name.Contains(parameters.Name));

        if (parameters.Description != null)
            query = query.Where(p => p.Description != null && p.Description.Contains(parameters.Description));

        if (parameters.PriceCentsMin.HasValue)
            query = query.Where(p => p.PriceCents >= parameters.PriceCentsMin);

        if (parameters.PriceCentsMax.HasValue)
            query = query.Where(p => p.PriceCents <= parameters.PriceCentsMax);

        if (parameters.StockMin.HasValue)
            query = query.Where(p => p.Stock >= parameters.StockMin);

        if (parameters.StockMax.HasValue)
            query = query.Where(p => p.Stock <= parameters.StockMax);
        
        if (parameters.Manufacturers.Length > 0)
            query = query.Where(p => p.Manufacturer != null 
                                     && parameters.Manufacturers.Contains(p.Manufacturer.Name));
        
        if (parameters.CategoriesIds.Length > 0)
            query = query.Where(p => parameters.CategoriesIds.Contains(p.PrimaryCategoryId)
                || parameters.CategoriesIds.Intersect(p.Categories.Select(c => c.Id)).Any());
        
        return query;
    }
    
    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sortBy, SortDirection direction)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            sortBy = "Created";

        var parameter = Expression.Parameter(typeof(Product), "p");

        var propertyAccess = sortBy.Contains('.')
            ? sortBy.Split('.').Aggregate((Expression)parameter, Expression.PropertyOrField)
            : Expression.PropertyOrField(parameter, sortBy);

        var orderByExp = Expression.Lambda(propertyAccess, parameter);
        var methodName = direction == SortDirection.Asc ? "OrderBy" : "OrderByDescending";

        var resultExp = Expression.Call(typeof(Queryable), methodName,
            [typeof(Product), propertyAccess.Type],
            query.Expression, Expression.Quote(orderByExp));

        return query.Provider.CreateQuery<Product>(resultExp);
    }
    
    private static IQueryable<Product> ApplyPagination(IQueryable<Product> query, int pageNumber, int pageSize)
    {
        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
}