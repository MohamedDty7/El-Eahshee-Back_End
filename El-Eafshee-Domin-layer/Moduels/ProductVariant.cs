using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class ProductVariant
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; } // المنتج الأساسي
        
        [StringLength(50)]
        public string? Color { get; set; } // اللون
        
        [StringLength(50)]
        public string? Size { get; set; } // الحجم
        
        [StringLength(50)]
        public string? Material { get; set; } // المادة
        
        [StringLength(100)]
        public string? VariantName { get; set; } // اسم المتغير (مثل: أحمر - كبير)
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PriceAdjustment { get; set; } // تعديل السعر (إضافة أو خصم)
        
        public int StockQuantity { get; set; } = 0; // الكمية المتوفرة لهذا المتغير
        
        [StringLength(500)]
        public string? ImageUrl { get; set; } // صورة خاصة بهذا المتغير
        
        public bool IsAvailable { get; set; } = true;
        
        public string? SKU { get; set; } // رقم المنتج الفريد
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual Products? Product { get; set; }
    }
}




