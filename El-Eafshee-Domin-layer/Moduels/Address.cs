using System;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Address
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // المستخدم صاحب العنوان
        
        [Required]
        [StringLength(200)]
        public string StreetAddress { get; set; } = string.Empty; // العنوان التفصيلي
        
        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty; // المدينة
        
        [Required]
        [StringLength(100)]
        public string State { get; set; } = string.Empty; // المحافظة/المنطقة
        
        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; } = string.Empty; // الرمز البريدي
        
        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty; // الدولة
        
        [StringLength(50)]
        public string? Label { get; set; } // تسمية العنوان (مثل: المنزل، العمل)
        
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? RecipientName { get; set; } // اسم المستلم
        
        public bool IsDefault { get; set; } = false; // هل هو العنوان الافتراضي
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual Users? User { get; set; }
    }
}




