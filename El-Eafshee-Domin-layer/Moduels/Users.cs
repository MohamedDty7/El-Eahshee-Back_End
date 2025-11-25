using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace El_Eafshee_Domin_layer.Moduels
{
     public class Users : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        
        // العلاقات
        public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>(); // طلبات العميل
        public virtual ICollection<Reviews> Reviews { get; set; } = new List<Reviews>(); // تقييمات المستخدم
        public virtual ICollection<Products> Products { get; set; } = new List<Products>(); // الأثاث الذي يبيعه المستخدم
        public virtual ICollection<CustomOrder> CustomOrders { get; set; } = new List<CustomOrder>(); // الطلبات الخاصة
        public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>(); // الرسائل المرسلة
        public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>(); // الرسائل المستقبلة
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>(); // الإشعارات
        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>(); // سلة التسوق
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>(); // قائمة المفضلة
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>(); // عناوين الشحن
    }
}
