using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using El_Eafshee_Domin_layer.Moduels;

namespace El_Eafshee_Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets للجداول
        public DbSet<Products> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<CustomOrder> CustomOrders { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Shipping> Shippings { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // تكوين Category
            builder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                
                // علاقة Category مع نفسها (Parent-Child)
                entity.HasOne(c => c.ParentCategory)
                      .WithMany(c => c.SubCategories)
                      .HasForeignKey(c => c.ParentCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين Products
            builder.Entity<Products>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.DiscountPrice).HasColumnType("decimal(18,2)");
                entity.Property(p => p.StockQuantity).IsRequired();
                entity.Property(p => p.Rating).HasColumnType("decimal(18,2)");
                
                // علاقة Products مع Users (Seller)
                entity.HasOne(p => p.Seller)
                      .WithMany(u => u.Products)
                      .HasForeignKey(p => p.SellerId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // علاقة Products مع Category
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // تكوين ProductImage
            builder.Entity<ProductImage>(entity =>
            {
                entity.HasKey(pi => pi.Id);
                entity.Property(pi => pi.ImageUrl).IsRequired().HasMaxLength(500);
                
                // علاقة ProductImage مع Products
                entity.HasOne(pi => pi.Product)
                      .WithMany(p => p.ProductImages)
                      .HasForeignKey(pi => pi.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // تكوين ProductVariant
            builder.Entity<ProductVariant>(entity =>
            {
                entity.HasKey(pv => pv.Id);
                entity.Property(pv => pv.PriceAdjustment).HasColumnType("decimal(18,2)");
                
                // علاقة ProductVariant مع Products
                entity.HasOne(pv => pv.Product)
                      .WithMany(p => p.ProductVariants)
                      .HasForeignKey(pv => pv.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // تكوين ShoppingCart
            builder.Entity<ShoppingCart>(entity =>
            {
                entity.HasKey(sc => sc.Id);
                entity.Property(sc => sc.UnitPrice).HasColumnType("decimal(18,2)");
                
                // علاقة ShoppingCart مع Users
                entity.HasOne(sc => sc.User)
                      .WithMany(u => u.ShoppingCarts)
                      .HasForeignKey(sc => sc.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // علاقة ShoppingCart مع Products
                entity.HasOne(sc => sc.Product)
                      .WithMany(p => p.ShoppingCarts)
                      .HasForeignKey(sc => sc.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // منع إضافة نفس المنتج مرتين في السلة
                entity.HasIndex(sc => new { sc.UserId, sc.ProductId }).IsUnique();
            });

            // تكوين Wishlist
            builder.Entity<Wishlist>(entity =>
            {
                entity.HasKey(w => w.Id);
                
                // علاقة Wishlist مع Users
                entity.HasOne(w => w.User)
                      .WithMany(u => u.Wishlists)
                      .HasForeignKey(w => w.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // علاقة Wishlist مع Products
                entity.HasOne(w => w.Product)
                      .WithMany(p => p.Wishlists)
                      .HasForeignKey(w => w.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // منع إضافة نفس المنتج مرتين في المفضلة
                entity.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
            });

            // تكوين Address
            builder.Entity<Address>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.StreetAddress).IsRequired().HasMaxLength(200);
                entity.Property(a => a.City).IsRequired().HasMaxLength(100);
                entity.Property(a => a.State).IsRequired().HasMaxLength(100);
                entity.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                entity.Property(a => a.Country).IsRequired().HasMaxLength(100);
                
                // علاقة Address مع Users
                entity.HasOne(a => a.User)
                      .WithMany(u => u.Addresses)
                      .HasForeignKey(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // تكوين Orders
            builder.Entity<Orders>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.OrderNumber).HasMaxLength(50);
                entity.Property(o => o.SubTotal).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(o => o.ShippingCost).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(o => o.TotalPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(o => o.OrderStatus).HasMaxLength(50).HasDefaultValue("Pending");
                
                // علاقة Orders مع Users (Customer)
                entity.HasOne(o => o.Customer)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // علاقة Orders مع Address
                entity.HasOne(o => o.Address)
                      .WithMany()
                      .HasForeignKey(o => o.AddressId)
                      .OnDelete(DeleteBehavior.SetNull);
                
                // علاقة Orders مع Coupon
                entity.HasOne(o => o.Coupon)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CouponId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // تكوين OrderItem
            builder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(oi => oi.DiscountAmount).HasColumnType("decimal(18,2)");
                entity.Property(oi => oi.TotalPrice).HasColumnType("decimal(18,2)").IsRequired();
                
                // علاقة OrderItem مع Orders
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // علاقة OrderItem مع Products
                entity.HasOne(oi => oi.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(oi => oi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين Coupon
            builder.Entity<Coupon>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Code).IsRequired().HasMaxLength(50);
                entity.Property(c => c.DiscountType).HasMaxLength(20).HasDefaultValue("Percentage");
                entity.Property(c => c.DiscountValue).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(c => c.MinimumPurchaseAmount).HasColumnType("decimal(18,2)");
                entity.Property(c => c.MaximumDiscountAmount).HasColumnType("decimal(18,2)");
                
                // فهرس فريد على Code
                entity.HasIndex(c => c.Code).IsUnique();
            });

            // تكوين Payment
            builder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(p => p.PaymentStatus).HasMaxLength(50).HasDefaultValue("Pending");
                entity.Property(p => p.TransactionId).HasMaxLength(200);
                
                // علاقة Payment مع Orders
                entity.HasOne(p => p.Order)
                      .WithMany(o => o.Payments)
                      .HasForeignKey(p => p.OrderId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين Shipping
            builder.Entity<Shipping>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.ShippingCompany).IsRequired().HasMaxLength(100);
                entity.Property(s => s.TrackingNumber).HasMaxLength(100);
                entity.Property(s => s.ShippingCost).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(s => s.ShippingStatus).HasMaxLength(50).HasDefaultValue("Pending");
                entity.Property(s => s.ShippingAddress).IsRequired().HasMaxLength(200);
                
                // علاقة Shipping مع Orders (One-to-One)
                entity.HasOne(s => s.Order)
                      .WithOne(o => o.Shipping)
                      .HasForeignKey<Shipping>(s => s.OrderId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين CustomOrder
            builder.Entity<CustomOrder>(entity =>
            {
                entity.HasKey(co => co.Id);
                entity.Property(co => co.Title).IsRequired().HasMaxLength(200);
                entity.Property(co => co.Description).IsRequired().HasMaxLength(2000);
                entity.Property(co => co.Budget).HasColumnType("decimal(18,2)");
                entity.Property(co => co.OrderStatus).HasMaxLength(50).HasDefaultValue("Pending");
                
                // علاقة CustomOrder مع Users (Customer)
                entity.HasOne(co => co.Customer)
                      .WithMany(u => u.CustomOrders)
                      .HasForeignKey(co => co.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين Reviews
            builder.Entity<Reviews>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Rating).IsRequired();
                entity.ToTable(t => t.HasCheckConstraint("CK_Rating_Range", "[Rating] >= 1 AND [Rating] <= 5"));
                
                // علاقة Reviews مع Users
                entity.HasOne(r => r.User)
                      .WithMany(u => u.Reviews)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // علاقة Reviews مع Products
                entity.HasOne(r => r.Product)
                      .WithMany(p => p.Reviews)
                      .HasForeignKey(r => r.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // منع تقييم نفس المنتج مرتين من نفس المستخدم
                entity.HasIndex(r => new { r.UserId, r.ProductId }).IsUnique();
            });

            // تكوين Message
            builder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Content).IsRequired().HasMaxLength(1000);
                entity.Property(m => m.Subject).HasMaxLength(200);
                
                // علاقة Message مع Users (Sender)
                entity.HasOne(m => m.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // علاقة Message مع Users (Receiver)
                entity.HasOne(m => m.Receiver)
                      .WithMany(u => u.ReceivedMessages)
                      .HasForeignKey(m => m.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // تكوين Notification
            builder.Entity<Notification>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
                entity.Property(n => n.Message).IsRequired().HasMaxLength(500);
                entity.Property(n => n.Type).HasMaxLength(50).HasDefaultValue("Info");
                
                // علاقة Notification مع Users
                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // إضافة فهارس لتحسين الأداء
            builder.Entity<Category>()
                  .HasIndex(c => c.Name);
            
            builder.Entity<Products>()
                  .HasIndex(p => p.CategoryId);
            
            builder.Entity<Products>()
                  .HasIndex(p => p.SellerId);
            
            builder.Entity<Products>()
                  .HasIndex(p => p.SKU);
            
            builder.Entity<ProductImage>()
                  .HasIndex(pi => pi.ProductId);
            
            builder.Entity<ProductVariant>()
                  .HasIndex(pv => pv.ProductId);
            
            builder.Entity<ShoppingCart>()
                  .HasIndex(sc => sc.UserId);
            
            builder.Entity<Wishlist>()
                  .HasIndex(w => w.UserId);
            
            builder.Entity<Address>()
                  .HasIndex(a => a.UserId);
            
            builder.Entity<Orders>()
                  .HasIndex(o => o.CustomerId);
            
            builder.Entity<Orders>()
                  .HasIndex(o => o.OrderNumber);
            
            builder.Entity<Orders>()
                  .HasIndex(o => o.OrderStatus);
            
            builder.Entity<OrderItem>()
                  .HasIndex(oi => oi.OrderId);
            
            builder.Entity<OrderItem>()
                  .HasIndex(oi => oi.ProductId);
            
            builder.Entity<Coupon>()
                  .HasIndex(c => c.Code);
            
            builder.Entity<Coupon>()
                  .HasIndex(c => c.IsActive);
            
            builder.Entity<Payment>()
                  .HasIndex(p => p.OrderId);
            
            builder.Entity<Payment>()
                  .HasIndex(p => p.TransactionId);
            
            builder.Entity<Shipping>()
                  .HasIndex(s => s.OrderId);
            
            builder.Entity<Shipping>()
                  .HasIndex(s => s.TrackingNumber);
            
            builder.Entity<CustomOrder>()
                  .HasIndex(co => co.CustomerId);
            
            builder.Entity<CustomOrder>()
                  .HasIndex(co => co.OrderStatus);
            
            builder.Entity<Reviews>()
                  .HasIndex(r => r.ProductId);
            
            builder.Entity<Message>()
                  .HasIndex(m => m.SenderId);
            
            builder.Entity<Message>()
                  .HasIndex(m => m.ReceiverId);
            
            builder.Entity<Message>()
                  .HasIndex(m => m.IsRead);
            
            builder.Entity<Notification>()
                  .HasIndex(n => n.UserId);
            
            builder.Entity<Notification>()
                  .HasIndex(n => n.IsRead);

            // إضافة Roles يدوياً
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "a1b2c3d4-e5f6-4789-0123-456789abcdef"
                },
                new IdentityRole
                {
                    Id = "2",
                    Name = "Seller",
                    NormalizedName = "SELLER",
                    ConcurrencyStamp = "b2c3d4e5-f6a7-4890-1234-567890bcdefg"
                },
                new IdentityRole
                {
                    Id = "3",
                    Name = "Customer",
                    NormalizedName = "CUSTOMER",
                    ConcurrencyStamp = "c3d4e5f6-a7b8-4901-2345-678901cdefgh"
                }
            );
        }
    }
}
