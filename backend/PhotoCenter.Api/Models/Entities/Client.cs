// Models/Entities/Client.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Client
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
    public string? MiddleName { get; set; }  // ← Добавить ? для nullable
    
        
        [Required]
        [MaxLength(20)]
        public string Phone { get; set; }
        
        [MaxLength(100)]
        public string Email { get; set; }
        
        public int RoleId { get; set; }
        
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        
        public bool DiscountCard { get; set; } = false;
        
        public decimal PersonalDiscount { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        [ForeignKey("RoleId")]
    public virtual ClientRole? Role { get; set; }
    
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<SystemUser> SystemUsers { get; set; } = new List<SystemUser>();}
}