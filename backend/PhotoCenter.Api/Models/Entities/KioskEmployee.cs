// Models/Entities/KioskEmployee.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class KioskEmployee
    {
        [Key]
        [Column(Order = 0)]
        public int KioskId { get; set; }
        
        [Key]
        [Column(Order = 1)]
        public int EmployeeId { get; set; }
        
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("KioskId")]
        public virtual Kiosk Kiosk { get; set; }
        
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}