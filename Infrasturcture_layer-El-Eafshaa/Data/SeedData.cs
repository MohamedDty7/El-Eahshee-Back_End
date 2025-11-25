using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using El_Eafshee_Infrastructure.Data;

namespace El_Eafshee_Infrastructure.Data
{
    public static class SeedData
    {
        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Seller = "Seller";
            public const string Customer = "Customer";
        }

        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // قائمة الأدوار المطلوبة
            var roles = new[]
            {
                Roles.Admin,      // مدير النظام
                Roles.Seller,     // بائع الأثاث
                Roles.Customer   // عميل
            };

            foreach (var role in roles)
            {
                var roleExists = await roleManager.RoleExistsAsync(role);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<El_Eafshee_Domin_layer.Moduels.Users>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // إنشاء حساب Admin افتراضي
            var adminEmail = "admin@el-eafshee.com";
            var adminPassword = "Admin@123456"; // يجب تغييرها في الإنتاج

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new El_Eafshee_Domin_layer.Moduels.Users
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "مدير النظام"
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    // إضافة دور Admin للمستخدم
                    if (await roleManager.RoleExistsAsync(Roles.Admin))
                    {
                        await userManager.AddToRoleAsync(adminUser, Roles.Admin);
                    }
                }
            }
        }

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                // التأكد من إنشاء قاعدة البيانات
                var context = services.GetRequiredService<AppDbContext>();
                await context.Database.MigrateAsync();

                // إضافة Roles
                await SeedRolesAsync(services);

                // إضافة Admin User (اختياري - يمكن حذفه في الإنتاج)
                await SeedAdminUserAsync(services);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<AppDbContext>>();
                logger.LogError(ex, "حدث خطأ أثناء تهيئة البيانات الأولية");
            }
        }
    }
}

