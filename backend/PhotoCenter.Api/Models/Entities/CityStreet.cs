// Models/Entities/CityStreet.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class CityStreet
    {
        [Key]
        [Column(Order = 0)]
        public int CityId { get; set; }
        
        [Key]
        [Column(Order = 1)]
        public int StreetId { get; set; }
        
        // Навигационные свойства
        [ForeignKey("CityId")]
        public virtual City City { get; set; }
        
        [ForeignKey("StreetId")]
        public virtual Street Street { get; set; }
        
        public virtual ICollection<Address> Addresses { get; set; }
    }
}