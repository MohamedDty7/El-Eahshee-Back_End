using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Reviews
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // المستخدم الذي كتب التقييم
        
        [Required]
        public int ProductId { get; set; } // الأثاث المُقيّم
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // من 1 إلى 5
        
        [StringLength(1000)]
        public string? Comment { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual Users? User { get; set; }
        public virtual Products? Product { get; set; }
    }
}