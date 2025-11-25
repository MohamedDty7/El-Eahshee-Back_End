using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace El_Eafshee_Domin_layer.Moduels
{
    public class Products
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? FullDescription { get; set; } // وصف تفصيلي
        
        [Required]
        public decimal Price { get; set; }
        
        public decimal? DiscountPrice { get; set; }
        
        [Required]
        public int StockQuantity { get; set; }
        
        public int? CategoryId { get; set; } // الفئة (بدلاً من string)
        
        public string? SKU { get; set; } // رقم المنتج الفريد
        
        public string? ImageUrl { get; set; } // الصورة الرئيسية (للتوافق مع الكود القديم)
        
        public bool IsAvailable { get; set; } = true;
        
        public bool IsFeatured { get; set; } = false; // منتج مميز
        
        public int ViewCount { get; set; } = 0; // عدد المشاهدات
        
        public decimal? Rating { get; set; } // متوسط التقييم
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public string? SellerId { get; set; } // صاحب الأثاث (مستخدم)
        public virtual Users? Seller { get; set; }
        
        public virtual Category? Category { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Reviews> Reviews { get; set; } = new List<Reviews>();
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    }
}