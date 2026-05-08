using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// خدمة سجل الأدوية — المريض فقط يسجّل هل أخذ الدواء
    /// الطبيب والمراقب يشوفون السجل فقط
    /// </summary>
    public class MedicationLogService : IMedicationLogService
    {
        private readonly AppDbContext _db;

        public MedicationLogService(AppDbContext db) => _db = db;

        public async Task<MedicationLogResponseDto> LogAsync(
            CreateMedicationLogDto dto, string patientUserId)
        {
            // التحقق أن الدواء ينتمي لملف هذا المريض
            var medication = await _db.Medications
                .Include(m => m.PatientProfile)
                .FirstOrDefaultAsync(m => m.Id == dto.MedicationId);

            if (medication == null)
                throw new KeyNotFoundException("الدواء غير موجود");

            if (medication.PatientProfile.PatientUserId != patientUserId)
                throw new UnauthorizedAccessException("هذا الدواء لا ينتمي إليك");

            var log = new MedicationLog
            {
                MedicationId = dto.MedicationId,
                PatientUserId = patientUserId,
                IsTaken = dto.IsTaken,
                Note = dto.Note,
                LogDate = dto.LogDate
            };

            _db.MedicationLogs.Add(log);
            await _db.SaveChangesAsync();

            return new MedicationLogResponseDto
            {
                Id = log.Id,
                LogDate = log.LogDate,
                IsTaken = log.IsTaken,
                Note = log.Note,
                MedicationId = log.MedicationId,
                MedicationName = medication.Name
            };
        }

        public async Task<IEnumerable<MedicationLogResponseDto>> GetLogsAsync(
            int medicationId, string userId, string role)
        {
            var medication = await _db.Medications
                .Include(m => m.PatientProfile)
                .FirstOrDefaultAsync(m => m.Id == medicationId);

            if (medication == null)
                throw new KeyNotFoundException("الدواء غير موجود");

            // التحقق من الصلاحية
            var hasAccess = role switch
            {
                "Doctor" => medication.PatientProfile.DoctorId == userId,
                "Patient" => medication.PatientProfile.PatientUserId == userId,
                "Observer" => medication.PatientProfile.ObserverUserId == userId,
                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException("ليس لديك صلاحية");

            return await _db.MedicationLogs
                .Where(l => l.MedicationId == medicationId)
                .OrderByDescending(l => l.LogDate)
                .Select(l => new MedicationLogResponseDto
                {
                    Id = l.Id,
                    LogDate = l.LogDate,
                    IsTaken = l.IsTaken,
                    Note = l.Note,
                    MedicationId = l.MedicationId,
                    MedicationName = medication.Name
                })
                .ToListAsync();
        }
    }
}