using Application.DTOs;
using Application.Services.Result;

namespace Application.Services.Interfaces;

public interface ICartService
{
    Task<ServiceResult<CartDto>> GetByUserId(int userId);
    Task<ServiceResult<OrderDto>> CreateOrderFromCart(int userId, CreateOrderRequestDto model);
    Task<ServiceResult<CartDto>> AddProductToCart(int userId, AddToCartRequestDto model);
    Task<ServiceResult<CartDto>> ChangeProductQuantityInCart(int userId, int itemId, int newQuantity);
    Task<ServiceResult<object>> RemoveProductFromCart(int userId, int itemId);
}