using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.DTOs.Auth
{
    /// <summary>
    /// بيانات التسجيل — ترسل من التطبيق إلى الـ API
    /// تختلف حسب نوع المستخدم:
    /// - الطبيب: يسجل مباشرة بدون كود
    /// - المريض والمراقب: يحتاجان كود الربط ConnectionCode
    /// </summary>
    public class RegisterDto
    {
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// الدور: Doctor / Patient / Observer
        /// يحدد كيفية التسجيل والصلاحيات
        /// </summary>
        [Required(ErrorMessage = "نوع المستخدم مطلوب")]
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// كود الربط — مطلوب فقط للمريض والمراقب
        /// يتركه الطبيب فارغاً عند تسجيله
        /// </summary>
        public string? ConnectionCode { get; set; }
    }
}