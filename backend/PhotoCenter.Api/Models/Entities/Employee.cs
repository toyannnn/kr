// Models/Entities/Employee.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }
        
        [MaxLength(50)]
        public string MiddleName { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Login { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [MaxLength(20)]
        public string Phone { get; set; }
        
        [MaxLength(100)]
        public string Email { get; set; }
        
        public int RoleId { get; set; }
        
        public DateTime HireDate { get; set; }
        
        public string Status { get; set; } = "Активен";
        
        public int? BranchId { get; set; }
        public int? StoreId { get; set; }
        public int? KioskId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("RoleId")]
        public virtual EmployeeRole Role { get; set; }
        
        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }
        
        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }
        
        [ForeignKey("KioskId")]
        public virtual Kiosk Kiosk { get; set; }
        
        public virtual ICollection<StoreEmployee> StoreEmployees { get; set; }
        public virtual ICollection<KioskEmployee> KioskEmployees { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<SystemUser> SystemUsers { get; set; }
    }
}