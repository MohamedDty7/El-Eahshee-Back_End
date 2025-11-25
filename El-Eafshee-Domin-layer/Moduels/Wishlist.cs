using System;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Wishlist
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; // المستخدم صاحب قائمة المفضلة
        
        [Required]
        public int ProductId { get; set; } // المنتج المفضل
        
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        
        // العلاقات
        public virtual Users? User { get; set; }
        public virtual Products? Product { get; set; }
    }
}




