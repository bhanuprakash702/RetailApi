using WebAPI.Models.DTOs;

namespace WebAPI.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);
}   