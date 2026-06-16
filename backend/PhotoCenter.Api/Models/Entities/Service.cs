// Models/Entities/Service.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Service
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        [Required]
        public decimal Price { get; set; }
        
        public int CategoryId { get; set; }
        public int TypeId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("CategoryId")]
        public virtual ServiceCategory Category { get; set; }
        
        [ForeignKey("TypeId")]
        public virtual ServiceType Type { get; set; }
        
        public virtual ICollection<OrderService> OrderServices { get; set; }
    }
}