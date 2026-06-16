// Models/Entities/StoreEmployee.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class StoreEmployee
    {
        [Key]
        [Column(Order = 0)]
        public int StoreId { get; set; }
        
        [Key]
        [Column(Order = 1)]
        public int EmployeeId { get; set; }
        
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }
        
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}