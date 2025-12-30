using Application.Abstractions;
using Application.DTOs.Cart;
using Application.DTOs.Order;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Enums;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class CartService(
    IRepository<User> userRepository,
    IRepository<Order> orderRepository,
    IRepository<Product> productRepository,
    IRepository<Cart> cartRepository,
    IRepository<GiftCard> giftCardRepository)
    : ICartService
{
    public async Task<ServiceResult<CartDto>> GetByUserId(int userId)
    {
        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Cart not found");
        return ServiceResult<CartDto>.Ok(cart.Adapt<CartDto>());
    }

    public async Task<ServiceResult<OrderDto>> CreateOrderFromCart(int userId, CreateOrderRequestDto model)
    {
        var inputError = ValidateOrderInput<OrderDto>(model);
        if (inputError != null) return inputError;

        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
                .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.NotFound, "Cart not found");
        
        if (cart.GiftCard != null)
        {
            if (cart.GiftCard.Used)
                return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, "Gift card has already been used");
            var now = DateTime.UtcNow;
            if (cart.GiftCard.ValidFrom > now || cart.GiftCard.ValidTo < now)
                return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, "Gift card is not valid at this time");
        }

        var itemsError = ValidateCartItems<OrderDto>(cart, model);
        if (itemsError != null) return itemsError;

        var selectedItems = cart.ProductItems.Where(i => model.ItemIds.Contains(i.Id)).ToList();
        var stockError = ValidateStock<OrderDto>(selectedItems);
        if (stockError != null) return stockError;

        var order = new Order
        {
            UserId = userId,
            OrderStatus = OrderStatus.Created,
            Items =
            [
                .. selectedItems.Select(i => new ProductItemInOrder
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                })
            ]
        };

        await orderRepository.Add(order);
        await orderRepository.SaveAsync();

        foreach (var cartItem in selectedItems)
        {
            cart.ProductItems.Remove(cartItem);
            if (cartItem.Product != null)
            {
                cartItem.Product.Stock -= cartItem.Quantity;
            }
        }

        if (cart.GiftCard != null)
        {
            cart.GiftCard.UsedById = userId;
            cart.GiftCard.Used = true;
            cart.GiftCard.DateUsed = DateTime.UtcNow;

            order.GiftCard = cart.GiftCard;
            order.GiftCardId = cart.GiftCardId;
            
            cart.GiftCardId = null;
            cart.GiftCard = null;
            await giftCardRepository.SaveAsync();
            
            
        }

        await cartRepository.SaveAsync();

        return ServiceResult<OrderDto>.Ok(order.Adapt<OrderDto>());
    }

    public async Task<ServiceResult<CartDto>> AddProductToCart(int userId, AddToCartRequestDto model)
    {
        var quantityError = ValidateAddToCartInput<CartDto>(model);
        if (quantityError != null) return quantityError;

        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Cart not found");

        var product = await productRepository.GetById(model.ProductId);
        if (product == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Product not found.");

        var stockError = ValidateAddToCartStock<CartDto>(product, model);
        if (stockError != null) return stockError;

        var existingItem = cart.ProductItems.FirstOrDefault(i => i.ProductId == model.ProductId);

        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + model.Quantity;
            var existingItemError = ValidateExistingCartItem<CartDto>(product, existingItem, model, newQuantity);
            if (existingItemError != null) return existingItemError;

            existingItem.Quantity = newQuantity;
        }
        else
        {
            cart.ProductItems.Add(new ProductItemInCart
            {
                ProductId = model.ProductId,
                Quantity = model.Quantity,
                Cart = cart
            });
        }

        await cartRepository.SaveAsync();

        return ServiceResult<CartDto>.Ok(cart.Adapt<CartDto>());
    }

    public async Task<ServiceResult<CartDto>> ChangeProductQuantityInCart(int userId, int itemId, int newQuantity)
    {
        var quantityError = ValidateChangeQuantityInput<CartDto>(newQuantity);
        if (quantityError != null) return quantityError;

        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Cart not found");

        var item = cart.ProductItems.FirstOrDefault(i => i.Id == itemId);
        var itemError = ValidateCartItemExists<CartDto>(item);
        if (itemError != null) return itemError;

        var product = await productRepository.GetById(item!.ProductId);
        if (product == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Product not found.");

        if (newQuantity > product.Stock)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.BadRequest,
                $"Not enough stock for product '{product.Name}'. Available: {product.Stock}.");

        item.Quantity = newQuantity;
        await cartRepository.SaveAsync();

        return ServiceResult<CartDto>.Ok(cart.Adapt<CartDto>());
    }

    public async Task<ServiceResult<object>> RemoveProductFromCart(int userId, int itemId)
    {
        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Cart not found");
        var item = cart.ProductItems.FirstOrDefault(i => i.Id == itemId);

        var itemError = ValidateCartItemExists<object>(item);
        if (itemError != null) return itemError;

        cart.ProductItems.Remove(item!);
        await cartRepository.SaveAsync();

        return ServiceResult<object>.Ok(new { });
    }

    public async Task<ServiceResult<CartDto>> AddGiftCardToCart(int userId, string couponCode)
    {
        var giftCard = await giftCardRepository.AsQueryable()
            .FirstOrDefaultAsync(gc => gc.CouponCode == couponCode);
        if (giftCard == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Gift card not found");
        if (giftCard.Used)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.BadRequest, "Gift card has already been used");
        var now = DateTime.UtcNow;
        if (giftCard.ValidFrom > now || giftCard.ValidTo < now)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.BadRequest, "Gift card is not valid at this time");
        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<CartDto>.Fail(ServiceErrorType.NotFound, "Cart not found");

        cart.GiftCardId = giftCard.Id;
        cart.GiftCard = giftCard;
        await cartRepository.SaveAsync();

        return ServiceResult<CartDto>.Ok(cart.Adapt<CartDto>());
    }

    public async Task<ServiceResult<object>> RemoveGiftCardFromCart(int userId)
    {
        var cartId = (await userRepository.GetById(userId))?.Cart.Id;
        if (cartId == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "User not found");
        var cart = await cartRepository.AsQueryable()
            .Include(c => c.ProductItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.GiftCard)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Cart not found");

        cart.GiftCardId = null;
        cart.GiftCard = null;
        await cartRepository.SaveAsync();

        return ServiceResult<object>.Ok(new { });
    }


    #region Validation helpers

    private static ServiceResult<T>? ValidateOrderInput<T>(CreateOrderRequestDto model)
    {
        if (!model.ItemIds.Any())
            return ServiceResult<T>.Fail(ServiceErrorType.BadRequest, "No items selected.");

        return model.ItemIds.Distinct().Count() != model.ItemIds.Count()
            ? ServiceResult<T>.Fail(ServiceErrorType.BadRequest, "Duplicate item IDs are not allowed.")
            : null;
    }

    private static ServiceResult<T>? ValidateCartItems<T>(Cart cart, CreateOrderRequestDto model)
    {
        if (cart.ProductItems.Count == 0)
            return ServiceResult<T>.Fail(ServiceErrorType.BadRequest, "Cart is empty.");

        var cartItemIds = cart.ProductItems.Select(i => i.Id).ToHashSet();
        var invalidIds = model.ItemIds.Where(id => !cartItemIds.Contains(id)).ToList();

        if (invalidIds.Count != 0)
            return ServiceResult<T>.Fail(ServiceErrorType.NotFound,
                $"Some items are not in your cart: {string.Join(", ", invalidIds)}");

        return null;
    }

    private static ServiceResult<T>? ValidateStock<T>(IEnumerable<ProductItemInCart> items)
    {
        var outOfStock = items
            .Where(i => i.Product == null || i.Product.Stock < i.Quantity)
            .Select(i =>
                $"{i.Product?.Name ?? $"Product#{i.ProductId}"} (requested {i.Quantity}, available {i.Product?.Stock ?? 0})")
            .ToList();

        if (outOfStock.Count != 0)
            return ServiceResult<T>.Fail(ServiceErrorType.BadRequest,
                $"Insufficient stock for: {string.Join("; ", outOfStock)}");

        return null;
    }


    private static ServiceResult<T>? ValidateAddToCartInput<T>(AddToCartRequestDto model)
    {
        return model.Quantity <= 0
            ? ServiceResult<T>.Fail(ServiceErrorType.BadRequest, "Quantity must be greater than zero.")
            : null;
    }

    private static ServiceResult<T>? ValidateAddToCartStock<T>(Product product, AddToCartRequestDto model)
    {
        if (product.Stock < model.Quantity)
            return ServiceResult<T>.Fail(ServiceErrorType.BadRequest,
                $"Not enough stock for product '{product.Name}'. Available: {product.Stock}.");

        return null;
    }

    private static ServiceResult<T>? ValidateChangeQuantityInput<T>(int newQuantity)
    {
        return newQuantity <= 0
            ? ServiceResult<T>.Fail(ServiceErrorType.BadRequest, "Quantity must be greater than zero.")
            : null;
    }

    private static ServiceResult<T>? ValidateExistingCartItem<T>(
        Product product,
        ProductItemInCart existingItem,
        AddToCartRequestDto model,
        int newQuantity)
    {
        if (newQuantity <= product.Stock) return null;
        var available = product.Stock - existingItem.Quantity;
        return ServiceResult<T>.Fail(ServiceErrorType.BadRequest,
            $"Cannot add {model.Quantity} more of '{product.Name}'. Only {available} left in stock.");
    }

    private static ServiceResult<T>? ValidateCartItemExists<T>(ProductItemInCart? item)
    {
        return item == null
            ? ServiceResult<T>.Fail(ServiceErrorType.NotFound, "Cart item not found.")
            : null;
    }

    #endregion
}