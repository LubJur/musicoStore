using System.Linq.Expressions;
using Application.Abstractions;
using Application.DTOs.GiftCard;
using Application.DTOs.Pagination;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Query;

public class GiftCardQueryHandler(IRepository<GiftCard> giftCardRepository)
{
    public async Task<PagedResponse<GiftCardDto>> ExecuteAsync(GiftCardQueryParameters parameters)
    {
        IQueryable<GiftCard> query = giftCardRepository.AsQueryable()
            .Include(x => x.UsedBy);

        var filteredQuery = ApplyFilters(query, parameters);
        var sortedQuery = ApplySorting(filteredQuery, parameters.SortBy, parameters.SortOrder);

        var totalCount = await sortedQuery.CountAsync();
        var pagedQuery = ApplyPagination(sortedQuery, parameters.PageNumber, parameters.PageSize);
        var items = await pagedQuery.ProjectToType<GiftCardDto>().ToListAsync();

        return new PagedResponse<GiftCardDto>(items, totalCount, parameters.PageNumber, parameters.PageSize);
    }

    private static IQueryable<GiftCard> ApplyFilters(IQueryable<GiftCard> query, GiftCardQueryParameters parameters)
    {
        if (parameters.PriceReductionFrom != null)
            query = query.Where(p => p.PriceReduction >= parameters.PriceReductionFrom);

        if (parameters.PriceReductionTo != null)
            query = query.Where(p => p.PriceReduction <= parameters.PriceReductionTo);

        if (parameters.Used != null)
            query = query.Where(p => p.Used == parameters.Used);

        if (parameters.UsedById != null)
            query = query.Where(p => p.UsedBy != null && p.UsedBy.Id == parameters.UsedById);

        return query;
    }

    private static IQueryable<GiftCard> ApplySorting(IQueryable<GiftCard> query, string? sortBy,
        SortDirection direction)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            sortBy = "Created";

        var parameter = Expression.Parameter(typeof(GiftCard), "p");

        var propertyAccess = sortBy.Contains('.')
            ? sortBy.Split('.').Aggregate((Expression)parameter, Expression.PropertyOrField)
            : Expression.PropertyOrField(parameter, sortBy);

        var orderByExp = Expression.Lambda(propertyAccess, parameter);
        var methodName = direction == SortDirection.Asc ? "OrderBy" : "OrderByDescending";

        var resultExp = Expression.Call(typeof(Queryable), methodName,
            [typeof(GiftCard), propertyAccess.Type],
            query.Expression, Expression.Quote(orderByExp));

        return query.Provider.CreateQuery<GiftCard>(resultExp);
    }

    private static IQueryable<GiftCard> ApplyPagination(IQueryable<GiftCard> query, int pageNumber, int pageSize)
    {
        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
}