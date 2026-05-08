using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// خدمة ملفات المرضى — تُنفّذ المنطق التجاري لإدارة الملفات
    ///
    /// الصلاحيات:
    /// - الطبيب: إنشاء وعرض ملفاته فقط
    /// - المريض: عرض ملفه الشخصي فقط
    /// - المراقب: عرض الملف الذي يراقبه فقط
    /// </summary>
    public class PatientProfileService : IPatientProfileService
    {
        private readonly AppDbContext _db;

        public PatientProfileService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PatientProfileResponseDto> CreateAsync(
            CreatePatientProfileDto dto, string doctorId)
        {
            // ======== توليد كود ربط فريد ========
            // ننشئ كوداً عشوائياً ونتحقق من عدم تكراره في قاعدة البيانات
            string connectionCode;
            do
            {
                connectionCode = GenerateConnectionCode();
            }
            while (await _db.PatientProfiles.AnyAsync(p => p.ConnectionCode == connectionCode));

            var profile = new PatientProfile
            {
                PatientName = dto.PatientName,
                Age = dto.Age,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Diagnosis = dto.Diagnosis,
                MedicalHistory = dto.MedicalHistory,
                Allergies = dto.Allergies,
                ConnectionCode = connectionCode,
                DoctorId = doctorId
            };

            _db.PatientProfiles.Add(profile);
            await _db.SaveChangesAsync();

            // إعادة تحميل البيانات مع علاقة الطبيب
            await _db.Entry(profile).Reference(p => p.Doctor).LoadAsync();

            return MapToDto(profile);
        }

        public async Task<PatientProfileResponseDto> GetByIdAsync(
            int id, string userId, string role)
        {
            var profile = await _db.PatientProfiles
                .Include(p => p.Doctor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                throw new KeyNotFoundException("ملف المريض غير موجود");

            // ======== التحقق من الصلاحيات ========
            var hasAccess = role switch
            {
                "Doctor" => profile.DoctorId == userId,
                "Patient" => profile.PatientUserId == userId,
                "Observer" => profile.ObserverUserId == userId,
                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException("ليس لديك صلاحية الوصول لهذا الملف");

            return MapToDto(profile);
        }

        public async Task<IEnumerable<PatientProfileResponseDto>> GetByDoctorAsync(string doctorId)
        {
            return await _db.PatientProfiles
                .Include(p => p.Doctor)
                .Where(p => p.DoctorId == doctorId && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<PatientProfileResponseDto> GetMyProfileAsync(string userId, string role)
        {
            PatientProfile? profile = null;

            if (role == "Patient")
                profile = await _db.PatientProfiles
                    .Include(p => p.Doctor)
                    .FirstOrDefaultAsync(p => p.PatientUserId == userId);
            else if (role == "Observer")
                profile = await _db.PatientProfiles
                    .Include(p => p.Doctor)
                    .FirstOrDefaultAsync(p => p.ObserverUserId == userId);

            if (profile == null)
                throw new KeyNotFoundException("لم يتم ربط حسابك بأي ملف مريض بعد");

            return MapToDto(profile);
        }

        public async Task<bool> DeleteAsync(int id, string doctorId)
        {
            var profile = await _db.PatientProfiles
                .FirstOrDefaultAsync(p => p.Id == id && p.DoctorId == doctorId);

            if (profile == null) return false;

            // حذف ناعم — نُخفي الملف بدلاً من حذفه نهائياً
            profile.IsActive = false;
            await _db.SaveChangesAsync();
            return true;
        }

        // ======== دوال مساعدة خاصة ========

        /// <summary>
        /// توليد كود ربط فريد مكوّن من 8 أحرف (حروف وأرقام كبيرة)
        /// مثال: A3BX9K2M
        /// </summary>
        private static string GenerateConnectionCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        /// <summary>تحويل النموذج إلى DTO للإرسال</summary>
        private static PatientProfileResponseDto MapToDto(PatientProfile p) => new()
        {
            Id = p.Id,
            PatientName = p.PatientName,
            Age = p.Age,
            Gender = p.Gender,
            PhoneNumber = p.PhoneNumber,
            Address = p.Address,
            Diagnosis = p.Diagnosis,
            MedicalHistory = p.MedicalHistory,
            Allergies = p.Allergies,
            ConnectionCode = p.ConnectionCode,
            CreatedAt = p.CreatedAt,
            IsActive = p.IsActive,
            DoctorName = p.Doctor?.FullName ?? "غير محدد",
            HasPatientLinked = p.PatientUserId != null,
            HasObserverLinked = p.ObserverUserId != null
        };
    }
}