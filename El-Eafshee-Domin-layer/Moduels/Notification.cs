using System;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // المستخدم الذي سيستقبل الإشعار
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty; // عنوان الإشعار
        
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty; // محتوى الإشعار
        
        [StringLength(50)]
        public string Type { get; set; } = "Info"; // Info, Success, Warning, Error, Order, Message
        
        public bool IsRead { get; set; } = false; // هل تمت قراءة الإشعار
        
        [StringLength(200)]
        public string? Link { get; set; } // رابط متعلق بالإشعار (مثل رابط الطلب)
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReadAt { get; set; } // وقت قراءة الإشعار
        
        // العلاقات
        public virtual Users? User { get; set; }
    }
}




