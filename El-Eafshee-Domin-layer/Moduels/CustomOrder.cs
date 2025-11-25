using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class CustomOrder
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerId { get; set; } = string.Empty; // العميل الذي طلب طلب خاص
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty; // عنوان الطلب الخاص
        
        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty; // وصف تفصيلي للطلب
        
        [StringLength(50)]
        public string Category { get; set; } = string.Empty; // نوع الأثاث المطلوب
        
        [StringLength(50)]
        public string? Material { get; set; } // المادة المطلوبة
        
        [StringLength(50)]
        public string? Color { get; set; } // اللون المطلوب
        
        [StringLength(20)]
        public string? Size { get; set; } // الحجم المطلوب
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Budget { get; set; } // الميزانية المتوقعة
        
        [StringLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string OrderStatus { get; set; } = "Pending"; // Pending, UnderReview, Accepted, InProgress, Completed, Rejected
        
        [StringLength(500)]
        public string? AdminNotes { get; set; } // ملاحظات من الإدارة
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        // العلاقات
        public virtual Users? Customer { get; set; }
    }
}




