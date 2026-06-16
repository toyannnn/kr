// Models/Entities/ServiceCategory.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PhotoCenter.Api.Models.Entities
{
    public class ServiceCategory
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        // Навигационные свойства
        public virtual ICollection<Service> Services { get; set; }
    }
}