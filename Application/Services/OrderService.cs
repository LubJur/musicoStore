using Application.Abstractions;
using Application.DTOs.Order;
using Application.DTOs.Pagination;
using Application.Query;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Enums;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepository;

    public OrderService(IRepository<Order> orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ServiceResult<OrderDto>> GetById(int id)
    {
        var order = await _orderRepository.GetById(id);

        return order == null
            ? ServiceResult<OrderDto>.Fail(ServiceErrorType.NotFound, $"Order #{id} not found.")
            : ServiceResult<OrderDto>.Ok(order.Adapt<OrderDto>());
    }

    public async Task<ServiceResult<PagedResponse<OrderOverviewDto>>> Fetch(OrderQueryParameters queryParameters)
    {
        var queryBuilder = new OrderQueryBuilder(_orderRepository.AsQueryable());

        var filteredQuery = queryBuilder.ApplyFilters(queryParameters);
        var sortedQuery =
            OrderQueryBuilder.ApplySorting(filteredQuery, queryParameters.SortBy, queryParameters.SortOrder);

        var totalCount = await sortedQuery.CountAsync();
        var pagedQuery =
            OrderQueryBuilder.ApplyPagination(sortedQuery, queryParameters.PageNumber, queryParameters.PageSize);
        var items = await pagedQuery.ProjectToType<OrderOverviewDto>().ToListAsync();

        return ServiceResult<PagedResponse<OrderOverviewDto>>.Ok(
            new PagedResponse<OrderOverviewDto>(items, totalCount, queryParameters.PageNumber,
                queryParameters.PageSize));
    }

    public async Task<ServiceResult<OrderDto>> ChangeOrderStatus(int id, OrderStatus orderStatus)
    {
        var order = await _orderRepository.GetById(id);

        if (order == null)
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.NotFound, $"Order #{id} not found.");

        if (order.OrderStatus == orderStatus)
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, "Order already has this status.");

        if (order.OrderStatus is OrderStatus.Cancelled or OrderStatus.Completed)
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest,
                $"Cannot change status of a {order.OrderStatus} order.");

        order.OrderStatus = orderStatus;

        if (orderStatus == OrderStatus.Completed)
        {
            var insufficientStock = order.Items
                .Where(i => i.Product != null && i.Product.Stock < i.Quantity)
                .Select(i => $"{i.Product!.Name} (available: {i.Product.Stock}, required: {i.Quantity})")
                .ToList();

            if (insufficientStock.Count > 0)
            {
                return ServiceResult<OrderDto>.Fail(ServiceErrorType.Conflict,
                    $"Cannot complete order — insufficient stock for: {string.Join("; ", insufficientStock)}");
            }

            foreach (var item in order.Items)
            {
                if (item.Product != null)
                    item.Product.Stock -= item.Quantity;
            }
        }

        await _orderRepository.SaveAsync();

        return ServiceResult<OrderDto>.Ok(order.Adapt<OrderDto>());
    }
}