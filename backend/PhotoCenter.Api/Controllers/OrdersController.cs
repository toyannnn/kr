// Controllers/OrdersController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Employee)
                .Include(o => o.OrderServices)
                    .ThenInclude(os => os.Service)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            
            var result = orders.Select(o => new
            {
                o.Id,
                o.OrderNumber,
                OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                o.Status,
                o.TotalAmount,
                o.IsUrgent,
                ClientName = o.Client != null ? $"{o.Client.LastName} {o.Client.FirstName}".Trim() : "Клиент",
                Items = o.OrderServices.Select(os => new { os.Service.Name, os.Quantity, os.PriceAtOrder })
                    .Concat(o.OrderProducts.Select(op => new { op.Product.Name, op.Quantity, op.PriceAtOrder }))
                    .ToList()
            });
            
            return Ok(result);
        }
        
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetClientOrders(int clientId)
        {
            var orders = await _context.Orders
                .Where(o => o.ClientId == clientId)
                .Include(o => o.OrderServices)
                    .ThenInclude(os => os.Service)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            
            var result = orders.Select(o => new
            {
                o.Id,
                o.OrderNumber,
                OrderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                o.Status,
                o.TotalAmount,
                o.IsUrgent,
                Items = o.OrderServices.Select(os => new { os.Service.Name, os.Quantity, os.PriceAtOrder })
                    .Concat(o.OrderProducts.Select(op => new { op.Product.Name, op.Quantity, op.PriceAtOrder }))
                    .ToList()
            });
            
            return Ok(result);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Employee)
                .Include(o => o.OrderServices)
                    .ThenInclude(os => os.Service)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
                
            if (order == null)
                return NotFound();
                
            var result = new
            {
                order.Id,
                order.OrderNumber,
                OrderDate = order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                order.Status,
                order.TotalAmount,
                order.IsUrgent,
                ClientName = order.Client != null ? $"{order.Client.LastName} {order.Client.FirstName}".Trim() : "Клиент",
                Items = order.OrderServices.Select(os => new { Type = "service", os.Service.Name, os.Quantity, os.PriceAtOrder })
                    .Concat(order.OrderProducts.Select(op => new { Type = "product", op.Product.Name, op.Quantity, op.PriceAtOrder }))
                    .ToList()
            };
            
            return Ok(result);
        }
        
        // Controllers/OrdersController.cs - исправленный CreateOrder
[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
{
    try
    {
        if (dto == null || dto.Items == null || dto.Items.Count == 0)
        {
            return BadRequest(new { message = "Заказ должен содержать хотя бы одну позицию" });
        }
        
        // Получение клиента
        var client = await _context.Clients
            .Include(c => c.Role)
            .FirstOrDefaultAsync(c => c.Id == dto.ClientId);
            
        if (client == null)
        {
            return BadRequest(new { message = "Клиент не найден" });
        }
        
        // Расчет стоимости
        decimal subtotal = 0;
        var orderServices = new List<OrderService>();
        var orderProducts = new List<OrderProduct>();
        
        foreach (var item in dto.Items)
        {
            if (item.ItemType == "service" && item.ServiceId.HasValue)
            {
                var service = await _context.Services.FindAsync(item.ServiceId.Value);
                if (service != null)
                {
                    var subtotalItem = service.Price * item.Quantity;
                    subtotal += subtotalItem;
                    orderServices.Add(new OrderService
                    {
                        ServiceId = service.Id,
                        Quantity = item.Quantity,
                        PriceAtOrder = service.Price,
                        Subtotal = subtotalItem
                    });
                    Console.WriteLine($"Added service: {service.Name}, price: {service.Price}, qty: {item.Quantity}, subtotal: {subtotalItem}");
                }
            }
            else if (item.ItemType == "product" && item.ProductId.HasValue)
            {
                var product = await _context.Products.FindAsync(item.ProductId.Value);
                if (product != null)
                {
                    var subtotalItem = product.Price * item.Quantity;
                    subtotal += subtotalItem;
                    orderProducts.Add(new OrderProduct
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        PriceAtOrder = product.Price,
                        Subtotal = subtotalItem
                    });
                    
                    // Списание товара со склада
                    product.Quantity -= item.Quantity;
                    Console.WriteLine($"Added product: {product.Name}, price: {product.Price}, qty: {item.Quantity}, subtotal: {subtotalItem}");
                }
            }
        }
        
        Console.WriteLine($"Subtotal: {subtotal}");
        
        decimal totalAmount = subtotal;
        
        // Срочность = x2
        if (dto.IsUrgent)
        {
            totalAmount *= 2;
        }
        
        // Скидка профессионалам (10%)
        if (client.Role != null && client.Role.Name == "Профессионал")
        {
            totalAmount *= 0.9m;
        }
        
        // Дисконтная карта (25%)
        if (client.DiscountCard)
        {
            totalAmount *= 0.75m;
        }
        
        // Скидка за большое количество (15% при >= 100)
        var totalQuantity = dto.Items.Where(i => i != null).Sum(i => i.Quantity);
        if (totalQuantity >= 100)
        {
            totalAmount *= 0.85m;
        }
        
        // Персональная скидка клиента
        if (client.PersonalDiscount > 0)
        {
            totalAmount *= (1 - client.PersonalDiscount / 100m);
        }
        
        totalAmount = Math.Round(totalAmount);
        
        Console.WriteLine($"Final total: {totalAmount}");
        
        // Генерация номера заказа
        var orderNumber = $"ЗАК-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        
        var order = new Order
        {
            OrderNumber = orderNumber,
            OrderDate = DateTime.UtcNow,
            Status = "Принят",
            TotalAmount = totalAmount,
            IsUrgent = dto.IsUrgent,
            ClientId = dto.ClientId,
            EmployeeId = dto.EmployeeId,
            BranchId = dto.BranchId,
            OrderServices = orderServices,
            OrderProducts = orderProducts,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        
        // Возвращаем созданный заказ
        // Controllers/OrdersController.cs - конец метода CreateOrder
// Возвращаем созданный заказ с правильным totalAmount
var result = new
{
    order.Id,
    order.OrderNumber,
    OrderDate = order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
    order.Status,
    TotalAmount = order.TotalAmount,  // ← должно быть так
    IsUrgent = order.IsUrgent,
    Items = orderServices.Select(os => new { os.Service.Name, os.Quantity, os.PriceAtOrder })
        .Concat(orderProducts.Select(op => new { op.Product.Name, op.Quantity, op.PriceAtOrder }))
        .ToList()
};

return Ok(result);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creating order: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
        return StatusCode(500, new { message = ex.Message });
    }
}        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest(new { message = "Статус не может быть пустым" });
            }
            
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound(new { message = "Заказ не найден" });
            }
                
            order.Status = status;
            if (status == "Выдан")
            {
                order.CompletionDate = DateTime.UtcNow;
            }
            order.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Статус заказа обновлен" });
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderDto dto)
        {
            try
            {
                if (dto == null || dto.Items == null || dto.Items.Count == 0)
                {
                    return BadRequest(new { message = "Заказ должен содержать хотя бы одну позицию" });
                }
                
                var order = await _context.Orders
                    .Include(o => o.Client)
                        .ThenInclude(c => c.Role)
                    .Include(o => o.OrderServices)
                    .Include(o => o.OrderProducts)
                    .FirstOrDefaultAsync(o => o.Id == id);
                    
                if (order == null)
                {
                    return NotFound(new { message = "Заказ не найден" });
                }
                
                if (order.Status != "Принят")
                {
                    return BadRequest(new { message = "Можно редактировать только заказы со статусом «Принят»" });
                }
                
                var client = order.Client;
                
                // Возврат товаров на склад
                foreach (var op in order.OrderProducts.ToList())
                {
                    var product = await _context.Products.FindAsync(op.ProductId);
                    if (product != null)
                    {
                        product.Quantity += op.Quantity;
                    }
                }
                
                // Удаление старых позиций из контекста
                _context.OrderServices.RemoveRange(order.OrderServices.ToList());
                _context.OrderProducts.RemoveRange(order.OrderProducts.ToList());
                
                // Обновление срочности
                order.IsUrgent = dto.IsUrgent;
                
                // Пересчет стоимости
                decimal subtotal = 0;
                
                foreach (var item in dto.Items)
                {
                    if (item.ItemType == "service" && item.ServiceId.HasValue)
                    {
                        var service = await _context.Services.FindAsync(item.ServiceId.Value);
                        if (service != null)
                        {
                            var subtotalItem = service.Price * item.Quantity;
                            subtotal += subtotalItem;
                            _context.OrderServices.Add(new OrderService
                            {
                                OrderId = order.Id,
                                ServiceId = service.Id,
                                Quantity = item.Quantity,
                                PriceAtOrder = service.Price,
                                Subtotal = subtotalItem
                            });
                        }
                    }
                    else if (item.ItemType == "product" && item.ProductId.HasValue)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId.Value);
                        if (product != null)
                        {
                            if (product.Quantity < item.Quantity)
                            {
                                return BadRequest(new { message = $"Недостаточно товара «{product.Name}». Доступно: {product.Quantity} шт." });
                            }
                            var subtotalItem = product.Price * item.Quantity;
                            subtotal += subtotalItem;
                            _context.OrderProducts.Add(new OrderProduct
                            {
                                OrderId = order.Id,
                                ProductId = product.Id,
                                Quantity = item.Quantity,
                                PriceAtOrder = product.Price,
                                Subtotal = subtotalItem
                            });
                            
                            product.Quantity -= item.Quantity;
                        }
                    }
                }
                
                decimal totalAmount = subtotal;
                
                if (dto.IsUrgent)
                {
                    totalAmount *= 2;
                }
                
                if (client != null && client.Role != null && client.Role.Name == "Профессионал")
                {
                    totalAmount *= 0.9m;
                }
                
                if (client != null && client.DiscountCard)
                {
                    totalAmount *= 0.75m;
                }
                
                var totalQuantity = dto.Items.Where(i => i != null).Sum(i => i.Quantity);
                if (totalQuantity >= 100)
                {
                    totalAmount *= 0.85m;
                }
                
                if (client != null && client.PersonalDiscount > 0)
                {
                    totalAmount *= (1 - client.PersonalDiscount / 100m);
                }
                
                totalAmount = Math.Round(totalAmount);
                
                order.TotalAmount = totalAmount;
                order.UpdatedAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                
                // Перезагружаем для получения навигационных свойств
                await _context.Entry(order).Collection(o => o.OrderServices).LoadAsync();
                await _context.Entry(order).Collection(o => o.OrderProducts).LoadAsync();
                foreach (var os in order.OrderServices)
                    await _context.Entry(os).Reference(x => x.Service).LoadAsync();
                foreach (var op in order.OrderProducts)
                    await _context.Entry(op).Reference(x => x.Product).LoadAsync();
                
                var result = new
                {
                    order.Id,
                    order.OrderNumber,
                    OrderDate = order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                    order.Status,
                    TotalAmount = order.TotalAmount,
                    IsUrgent = order.IsUrgent,
                    Items = order.OrderServices.Select(os => new { Type = "service", os.Service.Name, os.Quantity, os.PriceAtOrder })
                        .Concat(order.OrderProducts.Select(op => new { Type = "product", op.Product.Name, op.Quantity, op.PriceAtOrder }))
                        .ToList()
                };
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating order: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}