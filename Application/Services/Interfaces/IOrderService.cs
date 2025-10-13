using Application.DTOs.Order;
using Application.DTOs.Pagination;
using Application.Services.Result;
using Domain.Enums;

namespace Application.Services.Interfaces;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> GetById(int id);
    Task<ServiceResult<PagedResponse<OrderOverviewDto>>> Fetch(OrderQueryParameters queryParameters);
    Task<ServiceResult<OrderDto>> ChangeOrderStatus(int id, OrderStatus orderStatus);
}