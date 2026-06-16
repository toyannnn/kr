// Models/Entities/Kiosk.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Kiosk
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        public int ParentBranchId { get; set; }
        
        public int CityId { get; set; }
        public int StreetId { get; set; }
        public int BuildingId { get; set; }
        
        [Required]
        public DateTime OpenDate { get; set; }
        
        [MaxLength(20)]
        public string Phone { get; set; }
        
        [MaxLength(100)]
        public string Email { get; set; }
        
        [MaxLength(50)]
        public string WorkingHours { get; set; }
        
        public string Status { get; set; } = "Активна";
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("ParentBranchId")]
        public virtual Branch ParentBranch { get; set; }
        
        [ForeignKey("CityId,StreetId,BuildingId")]
        public virtual Address Address { get; set; }
        
        public virtual ICollection<KioskEmployee> KioskEmployees { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}