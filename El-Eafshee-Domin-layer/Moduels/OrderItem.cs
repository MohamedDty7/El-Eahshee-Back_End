using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class OrderItem
    {
        public int Id { get; set; }
        
        [Required]
        public int OrderId { get; set; } // الطلب الذي ينتمي إليه العنصر
        
        [Required]
        public int ProductId { get; set; } // المنتج
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } // سعر الوحدة عند الشراء
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; } // مبلغ الخصم إن وجد
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } // السعر الإجمالي للعنصر
        
        // العلاقات
        public virtual Orders? Order { get; set; }
        public virtual Products? Product { get; set; }
    }
}




