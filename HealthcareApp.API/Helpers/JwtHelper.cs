using HealthcareApp.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HealthcareApp.API.Helpers
{
    /// <summary>
    /// مساعد JWT — مسؤول عن إنشاء والتحقق من JWT Tokens
    ///
    /// آلية عمل JWT:
    /// 1. عند تسجيل الدخول: نُنشئ Token يحتوي على بيانات المستخدم (Claims)
    /// 2. كل طلب لاحق يرسل هذا الـ Token في الـ Header
    /// 3. الـ API يتحقق من صحة الـ Token قبل السماح بالوصول
    /// </summary>
    public class JwtHelper
    {
        private readonly IConfiguration _config;

        public JwtHelper(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// توليد JWT Token للمستخدم بعد تسجيل الدخول بنجاح
        /// </summary>
        /// <param name="user">بيانات المستخدم</param>
        /// <param name="patientProfileId">معرّف ملف المريض إن وُجد</param>
        public string GenerateToken(User user, int? patientProfileId = null)
        {
            // المفتاح السري من الإعدادات — يجب أن يكون 256 بت على الأقل
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JWT:SecretKey"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Claims — البيانات المضمّنة داخل الـ Token
            // هذه البيانات مقروءة من أي مكان بعد فك تشفير الـ Token
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),          // معرّف المستخدم
                new(ClaimTypes.Email, user.Email!),               // البريد الإلكتروني
                new(ClaimTypes.Name, user.FullName),              // الاسم
                new(ClaimTypes.Role, user.Role),                  // الدور
                new("FullName", user.FullName),                   // Claim مخصص للاسم
            };

            // إضافة معرّف ملف المريض إذا كان المستخدم مريضاً أو مراقباً
            if (patientProfileId.HasValue)
            {
                claims.Add(new("PatientProfileId", patientProfileId.Value.ToString()));
            }

            // إنشاء الـ Token مع مدة الصلاحية من الإعدادات
            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(
                    int.Parse(_config["JWT:ExpirationDays"] ?? "7")),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>استخراج معرّف المستخدم من الـ Token المرسل في الطلب</summary>
        public static string? GetUserId(ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>استخراج دور المستخدم من الـ Token</summary>
        public static string? GetUserRole(ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.Role);
    }
}