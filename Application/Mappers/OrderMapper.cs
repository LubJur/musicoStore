using Application.DTOs.Order;
using Domain.Models;
using Mapster;

namespace Application.Mappers
{
    public class OrderMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Order, OrderDto>()
                .Map(d => d.Id, o => o.Id)
                .Map(d => d.Created, o => o.Created)
                .Map(d => d.UserId, o => o.UserId)
                .Map(d => d.OrderStatus, o => o.OrderStatus)
                .Map(d => d.Items, s => s.Items);
        }
    }
}