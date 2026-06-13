using WebAPI.Models.Entities;

namespace WebAPI.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
}