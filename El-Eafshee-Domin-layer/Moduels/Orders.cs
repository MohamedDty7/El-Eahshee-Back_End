using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Orders
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerId { get; set; } = string.Empty; // العميل الذي طلب الأثاث
        
        public int? AddressId { get; set; } // عنوان الشحن
        
        [StringLength(50)]
        public string OrderNumber { get; set; } = string.Empty; // رقم الطلب الفريد
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } // المجموع الفرعي
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; } = 0; // تكلفة الشحن
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0; // مبلغ الخصم
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } // السعر الإجمالي
        
        public int? CouponId { get; set; } // الكوبون المستخدم إن وجد
        
        [StringLength(50)]
        public string OrderStatus { get; set; } = "Pending"; // Pending, Confirmed, Processing, Shipped, Delivered, Cancelled
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? DeliveryDate { get; set; }
        
        // العلاقات
        public virtual Users? Customer { get; set; }
        public virtual Address? Address { get; set; }
        public virtual Coupon? Coupon { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual Shipping? Shipping { get; set; }
    }
}