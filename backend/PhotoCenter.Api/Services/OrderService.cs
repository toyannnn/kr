// Services/OrderService.cs
using PhotoCenter.Api.Models.DTOs;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Client> _clientRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Service> _serviceRepository;
        
        public OrderService(
            IRepository<Order> orderRepository,
            IRepository<Client> clientRepository,
            IRepository<Product> productRepository,
            IRepository<Service> serviceRepository)
        {
            _orderRepository = orderRepository;
            _clientRepository = clientRepository;
            _productRepository = productRepository;
            _serviceRepository = serviceRepository;
        }
        
        public async Task<decimal> CalculateOrderTotalAsync(CreateOrderDto orderDto)
        {
            if (orderDto == null || orderDto.Items == null || !orderDto.Items.Any())
            {
                return 0;
            }
            
            decimal subtotal = 0;
            
            foreach (var item in orderDto.Items)
            {
                if (item == null) continue;
                
                if (item.ItemType == "service" && item.ServiceId.HasValue)
                {
                    var service = await _serviceRepository.GetByIdAsync(item.ServiceId.Value);
                    if (service != null)
                    {
                        subtotal += service.Price * item.Quantity;
                    }
                }
                else if (item.ItemType == "product" && item.ProductId.HasValue)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId.Value);
                    if (product != null)
                    {
                        subtotal += product.Price * item.Quantity;
                    }
                }
            }
            
            decimal total = subtotal;
            
            // Срочность = x2
            if (orderDto.IsUrgent)
            {
                total *= 2;
            }
            
            var client = await _clientRepository.GetByIdAsync(orderDto.ClientId);
            
            // Скидка профессионалам (10%)
            if (client != null && client.Role != null && client.Role.Name == "Профессионал")
            {
                total *= 0.9m;
            }
            
            // Дисконтная карта (25%)
            if (client != null && client.DiscountCard)
            {
                total *= 0.75m;
            }
            
            // Скидка за большое количество (15% при >= 100)
            var totalQuantity = orderDto.Items.Where(i => i != null).Sum(i => i.Quantity);
            if (totalQuantity >= 100)
            {
                total *= 0.85m;
            }
            
            // Персональная скидка клиента
            if (client != null && client.PersonalDiscount > 0)
            {
                total *= (1 - client.PersonalDiscount / 100m);
            }
            
            return Math.Round(total);
        }
        
        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto orderDto)
        {
            if (orderDto == null)
            {
                throw new ArgumentNullException(nameof(orderDto));
            }
            
            var totalAmount = await CalculateOrderTotalAsync(orderDto);
            
            var order = new Order
{
    OrderDate = DateTime.Now,
    Status = "Принят",
    TotalAmount = totalAmount,
    IsUrgent = orderDto.IsUrgent,
    ClientId = orderDto.ClientId,
    // Используем полное имя
    OrderServices = new List<PhotoCenter.Api.Models.Entities.OrderService>(),
    OrderProducts = new List<OrderProduct>()
};
            
            if (orderDto.Items != null)
            {
                foreach (var item in orderDto.Items.Where(i => i != null))
                {
                   if (item.ItemType == "service" && item.ServiceId.HasValue)
{
    var service = await _serviceRepository.GetByIdAsync(item.ServiceId.Value);
    if (service != null)
    {
        // Используем полное имя с пространством имен
        order.OrderServices.Add(new PhotoCenter.Api.Models.Entities.OrderService
{
    ServiceId = service.Id,
    Quantity = item.Quantity,
    PriceAtOrder = service.Price,
    Subtotal = service.Price * item.Quantity
});
                        }
                    }
                    else if (item.ItemType == "product" && item.ProductId.HasValue)
                    {
                        var product = await _productRepository.GetByIdAsync(item.ProductId.Value);
                        if (product != null)
                        {
                            order.OrderProducts.Add(new OrderProduct
                            {
                                ProductId = product.Id,
                                Quantity = item.Quantity,
                                PriceAtOrder = product.Price,
                                Subtotal = product.Price * item.Quantity
                            });
                            
                            // Обновление остатков товара
                            product.Quantity -= item.Quantity;
                            await _productRepository.UpdateAsync(product);
                        }
                    }
                }
            }
            
            var createdOrder = await _orderRepository.AddAsync(order);
            var result = await MapToResponseDto(createdOrder);
            return result ?? throw new InvalidOperationException("Не удалось создать заказ");
        }
        
        public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order != null ? await MapToResponseDto(order) : null;
        }
        
        public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            var result = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                var mapped = await MapToResponseDto(order);
                if (mapped != null)
                {
                    result.Add(mapped);
                }
            }
            return result;
        }
        
        public async Task<IEnumerable<OrderResponseDto>> GetClientOrdersAsync(int clientId)
        {
            var orders = await _orderRepository.FindAsync(o => o.ClientId == clientId);
            var result = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                var mapped = await MapToResponseDto(order);
                if (mapped != null)
                {
                    result.Add(mapped);
                }
            }
            return result;
        }
        
        public async Task<OrderResponseDto?> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new ArgumentException("Статус не может быть пустым", nameof(newStatus));
            }
            
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                return null;
            }
            
            order.Status = newStatus;
            await _orderRepository.UpdateAsync(order);
            
            return await MapToResponseDto(order);
        }
        
        private async Task<OrderResponseDto?> MapToResponseDto(Order order)
        {
            if (order == null)
            {
                return null;
            }
            
            var client = await _clientRepository.GetByIdAsync(order.ClientId);
            
            // Формируем полное имя клиента из частей
            string clientFullName = client != null 
                ? $"{client.LastName} {client.FirstName} {(client.MiddleName ?? "")}".Trim()
                : "Клиент";
            
            var items = new List<OrderItemResponseDto>();
            
            // Добавление услуг из заказа
            if (order.OrderServices != null)
            {
                foreach (var os in order.OrderServices)
                {
                    var service = await _serviceRepository.GetByIdAsync(os.ServiceId);
                    items.Add(new OrderItemResponseDto
                    {
                        Name = service?.Name ?? "Услуга",
                        Type = "service",
                        Quantity = os.Quantity,
                        Price = os.PriceAtOrder,
                        Subtotal = os.Subtotal
                    });
                }
            }
            
            // Добавление товаров из заказа
            if (order.OrderProducts != null)
            {
                foreach (var op in order.OrderProducts)
                {
                    var product = await _productRepository.GetByIdAsync(op.ProductId);
                    items.Add(new OrderItemResponseDto
                    {
                        Name = product?.Name ?? "Товар",
                        Type = "product",
                        Quantity = op.Quantity,
                        Price = op.PriceAtOrder,
                        Subtotal = op.Subtotal
                    });
                }
            }
            
            return new OrderResponseDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber ?? string.Empty,
                OrderDate = order.OrderDate,
                Status = order.Status ?? string.Empty,
                TotalAmount = order.TotalAmount,
                IsUrgent = order.IsUrgent,
                ClientName = clientFullName,
                Items = items
            };
        }
    }
}