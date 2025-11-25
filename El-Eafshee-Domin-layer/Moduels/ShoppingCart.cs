using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // المستخدم صاحب السلة
        
        [Required]
        public int ProductId { get; set; } // المنتج في السلة
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } // السعر عند الإضافة (لحفظ السعر الأصلي)
        
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual Users? User { get; set; }
        public virtual Products? Product { get; set; }
    }
}




