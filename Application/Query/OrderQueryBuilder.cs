using System.Linq.Expressions;
using Application.DTOs.Order;
using Application.DTOs.Pagination;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Query;

public class OrderQueryBuilder
{
    private readonly IQueryable<Order> _query;

    public OrderQueryBuilder(IQueryable<Order> source)
    {
        _query = source;
    }

    public IQueryable<Order> ApplyFilters(OrderQueryParameters parameters)
    {
        IQueryable<Order> query = _query
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product);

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

    public static IQueryable<Order> ApplySorting(IQueryable<Order> query, string? sortBy, SortDirection direction)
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

    public static IQueryable<Order> ApplyPagination(IQueryable<Order> query, int pageNumber, int pageSize)
    {
        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
}