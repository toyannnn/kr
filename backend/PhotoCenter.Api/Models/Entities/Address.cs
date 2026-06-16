// Models/Entities/Address.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class Address
    {
        [Key]
        [Column(Order = 0)]
        public int CityId { get; set; }
        
        [Key]
        [Column(Order = 1)]
        public int StreetId { get; set; }
        
        [Key]
        [Column(Order = 2)]
        public int BuildingId { get; set; }
        
        // Навигационные свойства
        [ForeignKey("CityId,StreetId")]
        public virtual CityStreet CityStreet { get; set; }
        
        [ForeignKey("BuildingId")]
        public virtual Building Building { get; set; }
        
        // Связи с точками продаж
        public virtual ICollection<Branch> Branches { get; set; }
        public virtual ICollection<Store> Stores { get; set; }
        public virtual ICollection<Kiosk> Kiosks { get; set; }
    }
}