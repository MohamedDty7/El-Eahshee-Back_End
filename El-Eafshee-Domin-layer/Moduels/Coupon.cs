using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Coupon
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty; // كود الكوبون
        
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string DiscountType { get; set; } = "Percentage"; // Percentage, FixedAmount
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; } // قيمة الخصم (نسبة أو مبلغ ثابت)
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinimumPurchaseAmount { get; set; } // الحد الأدنى للشراء
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaximumDiscountAmount { get; set; } // الحد الأقصى للخصم
        
        public int? UsageLimit { get; set; } // عدد مرات الاستخدام المسموح
        
        public int UsedCount { get; set; } = 0; // عدد مرات الاستخدام الفعلية
        
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? EndDate { get; set; } // تاريخ انتهاء الكوبون
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // العلاقات
        public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>();
    }
}




