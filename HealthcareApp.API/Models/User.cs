using Microsoft.AspNetCore.Identity;

namespace HealthcareApp.API.Models
{
    /// <summary>
    /// نموذج المستخدم الأساسي — يرث من IdentityUser لدعم نظام المصادقة المدمج
    /// يحتوي على جميع بيانات المستخدم سواء كان طبيباً أو مريضاً أو مراقباً
    /// </summary>
    public class User : IdentityUser
    {
        /// <summary>الاسم الكامل للمستخدم بالعربية</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// دور المستخدم في النظام
        /// القيم المسموحة: Doctor, Patient, Observer
        /// </summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>تاريخ إنشاء الحساب</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>هل الحساب مفعّل؟</summary>
        public bool IsActive { get; set; } = true;

        // ======== العلاقات (Navigation Properties) ========

        /// <summary>
        /// إذا كان المستخدم طبيباً — هذه قائمة ملفات المرضى التي أنشأها
        /// علاقة One-to-Many: طبيب واحد → ملفات مرضى متعددة
        /// </summary>
        public ICollection<PatientProfile> CreatedPatientProfiles { get; set; }
            = new List<PatientProfile>();

        /// <summary>
        /// إذا كان المستخدم مريضاً — هذا هو ملفه الشخصي المرتبط بكود الربط
        /// علاقة One-to-One: مريض واحد ← ملف واحد
        /// </summary>
        public PatientProfile? LinkedPatientProfile { get; set; }

        /// <summary>
        /// إذا كان المستخدم مراقباً — هذا هو ملف المريض الذي يراقبه
        /// علاقة Many-to-One: مراقب واحد → ملف مريض واحد
        /// </summary>
        public PatientProfile? ObservedPatientProfile { get; set; }
    }
}