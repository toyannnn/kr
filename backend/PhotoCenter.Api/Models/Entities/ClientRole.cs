// Models/Entities/ClientRole.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PhotoCenter.Api.Models.Entities
{
    public class ClientRole
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        
        [MaxLength(200)]
        public string Description { get; set; }
        
        public decimal DefaultDiscount { get; set; } = 0;
        
        // Навигационные свойства
        public virtual ICollection<Client> Clients { get; set; }
    }
}