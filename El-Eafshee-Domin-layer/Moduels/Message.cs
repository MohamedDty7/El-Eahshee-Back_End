using System;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Message
    {
        public int Id { get; set; }
        
        [Required]
        public string SenderId { get; set; } = string.Empty; // المرسل
        
        [Required]
        public string ReceiverId { get; set; } = string.Empty; // المستقبل
        
        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty; // محتوى الرسالة
        
        [StringLength(200)]
        public string? Subject { get; set; } // موضوع الرسالة
        
        public bool IsRead { get; set; } = false; // هل تمت قراءة الرسالة
        
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReadAt { get; set; } // وقت قراءة الرسالة
        
        // العلاقات
        public virtual Users? Sender { get; set; }
        public virtual Users? Receiver { get; set; }
    }
}




