// Models/Entities/EmployeeRole.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PhotoCenter.Api.Models.Entities
{
    public class EmployeeRole
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        
        [MaxLength(200)]
        public string Description { get; set; }
        
        // Навигационные свойства
        public virtual ICollection<Employee> Employees { get; set; }
    }
}