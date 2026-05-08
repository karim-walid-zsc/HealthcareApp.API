namespace HealthcareApp.API.DTOs.Auth
{
    /// <summary>
    /// الاستجابة بعد تسجيل الدخول أو التسجيل بنجاح
    /// ترسل JWT Token مع بيانات المستخدم الأساسية
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>JWT Token للمصادقة في الطلبات التالية</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>تاريخ انتهاء الـ Token</summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>معرّف المستخدم</summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>الاسم الكامل</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>البريد الإلكتروني</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>الدور: Doctor / Patient / Observer</summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// معرّف ملف المريض المرتبط
        /// للمريض والمراقب فقط — يساعد التطبيق على التنقل للصفحة الصحيحة
        /// </summary>
        public int? PatientProfileId { get; set; }
    }
}