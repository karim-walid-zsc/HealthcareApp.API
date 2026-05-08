using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs.Auth;
using HealthcareApp.API.Helpers;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// خدمة المصادقة — تنفيذ منطق التسجيل وتسجيل الدخول
    ///
    /// منطق التسجيل:
    /// - الطبيب: يسجل مباشرة بدون كود ربط
    /// - المريض: يحتاج كود ربط → يُربط بملف المريض الموجود
    /// - المراقب: نفس المريض تماماً لكن بدور مختلف
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _db;
        private readonly JwtHelper _jwtHelper;

        public AuthService(
            UserManager<User> userManager,
            AppDbContext db,
            JwtHelper jwtHelper)
        {
            _userManager = userManager;
            _db = db;
            _jwtHelper = jwtHelper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            // ======== التحقق من عدم تكرار البريد الإلكتروني ========
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("البريد الإلكتروني مسجل مسبقاً");

            // ======== منطق الربط بكود الاتصال (للمريض والمراقب) ========
            PatientProfile? linkedProfile = null;
            if (dto.Role is "Patient" or "Observer")
            {
                if (string.IsNullOrEmpty(dto.ConnectionCode))
                    throw new InvalidOperationException("كود الربط مطلوب للمريض والمراقب");

                // البحث عن ملف المريض باستخدام الكود
                linkedProfile = await _db.PatientProfiles
                    .FirstOrDefaultAsync(p => p.ConnectionCode == dto.ConnectionCode && p.IsActive);

                if (linkedProfile == null)
                    throw new InvalidOperationException("كود الربط غير صحيح أو منتهي الصلاحية");

                // التحقق من عدم وجود مستخدم مرتبط مسبقاً
                if (dto.Role == "Patient" && linkedProfile.PatientUserId != null)
                    throw new InvalidOperationException("هذا الملف مرتبط بمريض بالفعل");

                if (dto.Role == "Observer" && linkedProfile.ObserverUserId != null)
                    throw new InvalidOperationException("هذا الملف مرتبط بمراقب بالفعل");
            }

            // ======== إنشاء المستخدم الجديد ========
            var user = new User
            {
                FullName = dto.FullName,
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Role = dto.Role,
                EmailConfirmed = true // في بيئة التطوير — نوافق تلقائياً
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("، ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"فشل إنشاء الحساب: {errors}");
            }

            // إضافة الدور للمستخدم
            await _userManager.AddToRoleAsync(user, dto.Role);

            // ======== ربط المستخدم بملف المريض ========
            if (linkedProfile != null)
            {
                if (dto.Role == "Patient")
                    linkedProfile.PatientUserId = user.Id;
                else
                    linkedProfile.ObserverUserId = user.Id;

                await _db.SaveChangesAsync();
            }

            // ======== توليد الـ Token وإرجاع الاستجابة ========
            var token = _jwtHelper.GenerateToken(user, linkedProfile?.Id);
            var expiry = DateTime.UtcNow.AddDays(7);

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiry,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = user.Role,
                PatientProfileId = linkedProfile?.Id
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            // ======== البحث عن المستخدم ========
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("البريد الإلكتروني أو كلمة المرور غير صحيحة");

            // ======== التحقق من كلمة المرور ========
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
                throw new UnauthorizedAccessException("البريد الإلكتروني أو كلمة المرور غير صحيحة");

            // ======== إيجاد ملف المريض المرتبط ========
            int? patientProfileId = null;
            if (user.Role == "Patient")
            {
                var profile = await _db.PatientProfiles
                    .FirstOrDefaultAsync(p => p.PatientUserId == user.Id);
                patientProfileId = profile?.Id;
            }
            else if (user.Role == "Observer")
            {
                var profile = await _db.PatientProfiles
                    .FirstOrDefaultAsync(p => p.ObserverUserId == user.Id);
                patientProfileId = profile?.Id;
            }

            var token = _jwtHelper.GenerateToken(user, patientProfileId);

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = user.Role,
                PatientProfileId = patientProfileId
            };
        }
    }
}