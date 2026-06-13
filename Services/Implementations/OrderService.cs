using WebAPI.Data;
using WebAPI.Models.DTOs;
using WebAPI.Models.Entities;
using WebAPI.Repositories.Interfaces;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ApplicationDbContext context,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _context = context;
        _logger=logger;
    }

    public async Task<OrderResponseDto> CreateAsync(CreateOrderDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        _logger.LogInformation( "Creating order for customer {Customer}",  dto.CustomerName);

        try
        {
            decimal totalAmount = 0;

            var order = new Order
            {
                CustomerName = dto.CustomerName,
                OrderDate = DateTime.UtcNow
            };

            foreach (var item in dto.Items)
            {
                var product =
                    await _productRepository.GetByIdAsync(item.ProductId);

                if (product == null)
                    throw new Exception(
                        $"Product {item.ProductId} not found");

                if (product.StockQuantity < item.Quantity)
                    throw new Exception(
                        $"Insufficient stock for {product.Name}");

                product.StockQuantity -= item.Quantity;

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                order.OrderItems.Add(orderItem);

                totalAmount +=
                    product.Price * item.Quantity;
            }

            order.TotalAmount = totalAmount;

            await _orderRepository.AddAsync(order);

            await transaction.CommitAsync();
            _logger.LogInformation(  "Order {OrderId} created successfully",  order.Id);
            return new OrderResponseDto
            {
                OrderId = order.Id,
                CustomerName = order.CustomerName,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate
            };
        }
        catch(Exception ex) 
        {
            await transaction.RollbackAsync();
            _logger.LogError(    ex,    "Order creation failed");
            throw;
        }    
    }
}