using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Payment
    {
        public int Id { get; set; }
        
        [Required]
        public int OrderId { get; set; } // الطلب المرتبط بالدفع
        
        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty; // مثل: CreditCard, Cash, BankTransfer, PayPal
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; } // المبلغ المدفوع
        
        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded
        
        [StringLength(200)]
        public string? TransactionId { get; set; } // رقم المعاملة من بوابة الدفع
        
        [StringLength(500)]
        public string? PaymentDetails { get; set; } // تفاصيل إضافية عن الدفع
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? CompletedAt { get; set; }
        
        // العلاقات
        public virtual Orders? Order { get; set; }
    }
}




