// Models/Entities/Order.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string OrderNumber { get; set; }
        
        [Required]
        public DateTime OrderDate { get; set; }
        
        public DateTime? CompletionDate { get; set; }
        
        [Required]
        public string Status { get; set; } = "Принят";
        
        public decimal TotalAmount { get; set; } = 0;
        
        public bool IsUrgent { get; set; } = false;
        public decimal UrgentSurcharge { get; set; } = 0;
        public decimal DiscountAmount { get; set; } = 0;
        
        public int ClientId { get; set; }
        public int? EmployeeId { get; set; }
        public int? BranchId { get; set; }
        public int? StoreId { get; set; }
        public int? KioskId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }
        
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
        
        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }
        
        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }
        
        [ForeignKey("KioskId")]
        public virtual Kiosk Kiosk { get; set; }
        
        public virtual ICollection<OrderService> OrderServices { get; set; }
        public virtual ICollection<OrderProduct> OrderProducts { get; set; }
    }
}