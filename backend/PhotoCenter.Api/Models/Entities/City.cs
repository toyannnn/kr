// Models/Entities/City.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PhotoCenter.Api.Models.Entities
{
    public class City
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Навигационные свойства
        public virtual ICollection<CityStreet> CityStreets { get; set; }
        public virtual ICollection<Address> Addresses { get; set; }
    }
}