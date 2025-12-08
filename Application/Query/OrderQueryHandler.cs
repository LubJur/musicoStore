using Application.Abstractions;
using Application.DTOs.Order;
using Application.DTOs.Pagination;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Application.Query;

public class OrderQueryHandler(IRepository<Order> orderRepository)
{
    public async Task<PagedResponse<OrderDto>> ExecuteAsync(OrderQueryParameters parameters)
    {
        IQueryable<Order> query = orderRepository.AsQueryable()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product);

        var filteredQuery = ApplyFilters(query, parameters);
        var sortedQuery = ApplySorting(filteredQuery, parameters.SortBy, parameters.SortOrder);

        var totalCount = await sortedQuery.CountAsync();
        var pagedQuery = ApplyPagination(sortedQuery, parameters.PageNumber, parameters.PageSize);
        var entities = await pagedQuery.ToListAsync();
        var items = entities.Adapt<List<OrderDto>>();
        return new PagedResponse<OrderDto>(items, totalCount, parameters.PageNumber, parameters.PageSize);
    }

    private static IQueryable<Order> ApplyFilters(IQueryable<Order> query, OrderQueryParameters parameters)
    {
        if (parameters.UserId.HasValue)
            query = query.Where(o => o.UserId == parameters.UserId.Value);

        if (parameters.Status.HasValue)
            query = query.Where(o => o.OrderStatus == parameters.Status.Value);

        if (parameters.CreatedAfter.HasValue)
            query = query.Where(o => o.Created >= parameters.CreatedAfter.Value);

        if (parameters.CreatedBefore.HasValue)
            query = query.Where(o => o.Created <= parameters.CreatedBefore.Value);

        if (parameters.PriceMin.HasValue)
            query = query.Where(o =>
                o.Items.Sum(i => (i.Product!.PriceCents * i.Quantity) / 100m) >= parameters.PriceMin.Value);

        if (parameters.PriceMax.HasValue)
            query = query.Where(o =>
                o.Items.Sum(i => (i.Product!.PriceCents * i.Quantity) / 100m) <= parameters.PriceMax.Value);

        if (parameters.ItemsMin.HasValue)
            query = query.Where(o => o.Items.Sum(i => i.Quantity) >= parameters.ItemsMin.Value);

        if (parameters.ItemsMax.HasValue)
            query = query.Where(o => o.Items.Sum(i => i.Quantity) <= parameters.ItemsMax.Value);

        return query;
    }

    private static IQueryable<Order> ApplySorting(IQueryable<Order> query, string? sortBy, SortDirection direction)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            sortBy = "Created";

        var parameter = Expression.Parameter(typeof(Order), "o");

        var propertyAccess = sortBy.Contains('.')
            ? sortBy.Split('.').Aggregate((Expression)parameter, Expression.PropertyOrField)
            : Expression.PropertyOrField(parameter, sortBy);

        var orderByExp = Expression.Lambda(propertyAccess, parameter);
        var methodName = direction == SortDirection.Asc ? "OrderBy" : "OrderByDescending";

        var resultExp = Expression.Call(typeof(Queryable), methodName,
            [typeof(Order), propertyAccess.Type],
            query.Expression, Expression.Quote(orderByExp));

        return query.Provider.CreateQuery<Order>(resultExp);
    }

    private static IQueryable<Order> ApplyPagination(IQueryable<Order> query, int pageNumber, int pageSize)
    {
        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
}