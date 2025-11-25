using System;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class ProductImage
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; } // المنتج الذي تنتمي إليه الصورة
        
        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? AltText { get; set; } // نص بديل للصورة
        
        public bool IsPrimary { get; set; } = false; // هل هي الصورة الرئيسية
        
        public int DisplayOrder { get; set; } = 0; // ترتيب عرض الصورة
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // العلاقات
        public virtual Products? Product { get; set; }
    }
}




