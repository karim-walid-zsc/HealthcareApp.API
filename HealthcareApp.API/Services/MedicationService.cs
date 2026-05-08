using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// خدمة الأدوية — إدارة الأدوية الموصوفة لكل مريض
    /// الطبيب فقط يستطيع الإضافة والتعديل والحذف
    /// المريض والمراقب يستطيعان العرض فقط
    /// </summary>
    public class MedicationService : IMedicationService
    {
        private readonly AppDbContext _db;

        public MedicationService(AppDbContext db) => _db = db;

        public async Task<MedicationResponseDto> CreateAsync(
            CreateMedicationDto dto, string doctorId)
        {
            // التحقق أن الملف ينتمي لهذا الطبيب
            var profile = await _db.PatientProfiles
                .FirstOrDefaultAsync(p => p.Id == dto.PatientProfileId && p.DoctorId == doctorId);

            if (profile == null)
                throw new UnauthorizedAccessException("لا يمكنك إضافة دواء لملف لا ينتمي إليك");

            var medication = new Medication
            {
                Name = dto.Name,
                Dosage = dto.Dosage,
                Schedule = dto.Schedule,
                Status = dto.Status,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DoctorNotes = dto.DoctorNotes,
                TakeWithFood = dto.TakeWithFood,
                PatientProfileId = dto.PatientProfileId
            };

            _db.Medications.Add(medication);
            await _db.SaveChangesAsync();

            return MapToDto(medication, profile.PatientName);
        }

        public async Task<IEnumerable<MedicationResponseDto>> GetByPatientProfileAsync(
            int profileId, string userId, string role)
        {
            // التحقق من الصلاحية
            var profile = await _db.PatientProfiles
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
                throw new KeyNotFoundException("الملف غير موجود");

            var hasAccess = role switch
            {
                "Doctor" => profile.DoctorId == userId,
                "Patient" => profile.PatientUserId == userId,
                "Observer" => profile.ObserverUserId == userId,
                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException("ليس لديك صلاحية");

            return await _db.Medications
                .Where(m => m.PatientProfileId == profileId)
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => MapToDto(m, profile.PatientName))
                .ToListAsync();
        }

        public async Task<MedicationResponseDto> UpdateAsync(
            int id, UpdateMedicationDto dto, string doctorId)
        {
            var medication = await _db.Medications
                .Include(m => m.PatientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medication == null)
                throw new KeyNotFoundException("الدواء غير موجود");

            if (medication.PatientProfile.DoctorId != doctorId)
                throw new UnauthorizedAccessException("لا يمكنك تعديل دواء لا ينتمي لملفاتك");

            // تحديث القيم الموجودة فقط (Partial Update)
            if (dto.Status != null) medication.Status = dto.Status;
            if (dto.DoctorNotes != null) medication.DoctorNotes = dto.DoctorNotes;
            if (dto.EndDate.HasValue) medication.EndDate = dto.EndDate;

            await _db.SaveChangesAsync();
            return MapToDto(medication, medication.PatientProfile.PatientName);
        }

        public async Task<bool> DeleteAsync(int id, string doctorId)
        {
            var medication = await _db.Medications
                .Include(m => m.PatientProfile)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medication == null || medication.PatientProfile.DoctorId != doctorId)
                return false;

            _db.Medications.Remove(medication);
            await _db.SaveChangesAsync();
            return true;
        }

        private static MedicationResponseDto MapToDto(Medication m, string patientName) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Dosage = m.Dosage,
            Schedule = m.Schedule,
            Status = m.Status,
            StartDate = m.StartDate,
            EndDate = m.EndDate,
            DoctorNotes = m.DoctorNotes,
            TakeWithFood = m.TakeWithFood,
            CreatedAt = m.CreatedAt,
            PatientProfileId = m.PatientProfileId,
            PatientName = patientName
        };
    }
}