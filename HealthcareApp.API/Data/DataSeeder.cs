using HealthcareApp.API.Models;
using Microsoft.AspNetCore.Identity;

namespace HealthcareApp.API.Data
{
    /// <summary>
    /// مُهيئ البيانات الأولية — يُنفَّذ عند تشغيل التطبيق لأول مرة
    /// ينشئ الأدوار الأساسية وحساب طبيب تجريبي للاختبار
    /// </summary>
    public static class DataSeeder
    {
        public static async Task SeedAsync(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // 1. إنشاء الأدوار إذا لم تكن موجودة
            string[] roles = { "Doctor", "Patient", "Observer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    Console.WriteLine($"✅ تم إنشاء دور: {role}");
                }
            }

            // 2. إنشاء حساب طبيب افتراضي للاختبار
            var doctorEmail = "doctor@healthcare.com";
            if (await userManager.FindByEmailAsync(doctorEmail) == null)
            {
                var doctor = new User
                {
                    FullName = "د. أحمد محمد",
                    UserName = doctorEmail,
                    Email = doctorEmail,
                    Role = "Doctor",
                    EmailConfirmed = true,
                    PhoneNumber = "0501234567"
                };

                var result = await userManager.CreateAsync(doctor, "Doctor@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(doctor, "Doctor");
                    Console.WriteLine("✅ تم إنشاء حساب الطبيب الافتراضي");
                    Console.WriteLine("   البريد: doctor@healthcare.com");
                    Console.WriteLine("   كلمة المرور: Doctor@123456");
                }
            }
        }
    }
}