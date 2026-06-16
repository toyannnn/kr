// Models/DTOs/CreateOrderDto.cs
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PhotoCenter.Api.Models.DTOs
{
    public class CreateOrderDto
    {
        [JsonPropertyName("clientId")]
        public int ClientId { get; set; }
        
        [JsonPropertyName("employeeId")]
        public int? EmployeeId { get; set; }
        
        [JsonPropertyName("branchId")]
        public int? BranchId { get; set; }
        
        [JsonPropertyName("isUrgent")]
        public bool IsUrgent { get; set; }
        
        [JsonPropertyName("items")]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
    
    public class CreateOrderItemDto
    {
        [JsonPropertyName("itemType")]
        public required string ItemType { get; set; }
        
        [JsonPropertyName("serviceId")]
        public int? ServiceId { get; set; }
        
        [JsonPropertyName("productId")]
        public int? ProductId { get; set; }
        
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; } = 1;
    }
    
    public class UpdateOrderDto
    {
        [JsonPropertyName("isUrgent")]
        public bool IsUrgent { get; set; }
        
        [JsonPropertyName("items")]
        public List<UpdateOrderItemDto> Items { get; set; } = new();
    }
    
    public class UpdateOrderItemDto
    {
        [JsonPropertyName("itemType")]
        public required string ItemType { get; set; }
        
        [JsonPropertyName("serviceId")]
        public int? ServiceId { get; set; }
        
        [JsonPropertyName("productId")]
        public int? ProductId { get; set; }
        
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; } = 1;
    }
}