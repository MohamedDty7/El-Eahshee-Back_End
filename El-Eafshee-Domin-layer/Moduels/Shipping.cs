using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Shipping
    {
        public int Id { get; set; }
        
        [Required]
        public int OrderId { get; set; } // الطلب المرتبط بالشحن
        
        [Required]
        [StringLength(100)]
        public string ShippingCompany { get; set; } = string.Empty; // شركة الشحن
        
        [StringLength(100)]
        public string? TrackingNumber { get; set; } // رقم التتبع
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; } // تكلفة الشحن
        
        [StringLength(50)]
        public string ShippingStatus { get; set; } = "Pending"; // Pending, InTransit, OutForDelivery, Delivered, Returned
        
        [StringLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? RecipientName { get; set; }
        
        public DateTime? EstimatedDeliveryDate { get; set; } // التاريخ المتوقع للتسليم
        
        public DateTime? ActualDeliveryDate { get; set; } // تاريخ التسليم الفعلي
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual Orders? Order { get; set; }
    }
}




