// Services/IOrderService.cs
using PhotoCenter.Api.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Services
{
    public interface IOrderService
    {
        Task<decimal> CalculateOrderTotalAsync(CreateOrderDto orderDto);
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto orderDto);
        
        // Возвращает OrderResponseDto? (может быть null, если заказ не найден)
        Task<OrderResponseDto?> GetOrderByIdAsync(int id);
        
        Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();
        Task<IEnumerable<OrderResponseDto>> GetClientOrdersAsync(int clientId);
        
        // Возвращает OrderResponseDto? (может быть null, если заказ не найден)
        Task<OrderResponseDto?> UpdateOrderStatusAsync(int orderId, string newStatus);
    }
}