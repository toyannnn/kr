// Models/Entities/OrderProduct.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoCenter.Api.Models.Entities
{
    public class OrderProduct
    {
        [Key]
        [Column(Order = 0)]
        public int OrderId { get; set; }
        
        [Key]
        [Column(Order = 1)]
        public int ProductId { get; set; }
        
        [Required]
        public int Quantity { get; set; } = 1;
        
        [Required]
        public decimal PriceAtOrder { get; set; }
        
        [Required]
        public decimal Subtotal { get; set; }
        
        // Навигационные свойства
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}