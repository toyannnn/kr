// Models/DTOs/OrderDto.cs
using System;
using System.Collections.Generic;

namespace PhotoCenter.Api.Models.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public bool IsUrgent { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public List<OrderItemResponseDto> Items { get; set; } = new();
    }
    
    public class OrderItemResponseDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
    }
}