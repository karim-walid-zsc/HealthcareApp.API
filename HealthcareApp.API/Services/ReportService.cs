using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// خدمة التقارير الطبية
    /// المريض والمراقب يرون التقارير المرئية (IsVisible = true) فقط
    /// الطبيب يرى جميع التقارير
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly AppDbContext _db;

        public ReportService(AppDbContext db) => _db = db;

        public async Task<ReportResponseDto> CreateAsync(CreateReportDto dto, string doctorId)
        {
            var profile = await _db.PatientProfiles
                .FirstOrDefaultAsync(p => p.Id == dto.PatientProfileId && p.DoctorId == doctorId);

            if (profile == null)
                throw new UnauthorizedAccessException("لا يمكنك إضافة تقرير لملف لا ينتمي إليك");

            var report = new Report
            {
                Title = dto.Title,
                Content = dto.Content,
                ReportType = dto.ReportType,
                UpdatedDiagnosis = dto.UpdatedDiagnosis,
                Recommendations = dto.Recommendations,
                IsVisible = dto.IsVisible,
                PatientProfileId = dto.PatientProfileId,
                DoctorId = doctorId
            };

            _db.Reports.Add(report);
            await _db.SaveChangesAsync();

            await _db.Entry(report).Reference(r => r.Doctor).LoadAsync();

            return MapToDto(report, profile.PatientName);
        }

        public async Task<IEnumerable<ReportResponseDto>> GetByPatientProfileAsync(
            int profileId, string userId, string role)
        {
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

            // المريض والمراقب يرون المرئي فقط — الطبيب يرى الكل
            var query = _db.Reports
                .Include(r => r.Doctor)
                .Where(r => r.PatientProfileId == profileId);

            if (role != "Doctor")
                query = query.Where(r => r.IsVisible);

            return await query
                .OrderByDescending(r => r.ReportDate)
                .Select(r => MapToDto(r, profile.PatientName))
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id, string doctorId)
        {
            var report = await _db.Reports
                .FirstOrDefaultAsync(r => r.Id == id && r.DoctorId == doctorId);

            if (report == null) return false;

            _db.Reports.Remove(report);
            await _db.SaveChangesAsync();
            return true;
        }

        private static ReportResponseDto MapToDto(Report r, string patientName) => new()
        {
            Id = r.Id,
            Title = r.Title,
            Content = r.Content,
            ReportType = r.ReportType,
            UpdatedDiagnosis = r.UpdatedDiagnosis,
            Recommendations = r.Recommendations,
            ReportDate = r.ReportDate,
            IsVisible = r.IsVisible,
            PatientProfileId = r.PatientProfileId,
            PatientName = patientName,
            DoctorName = r.Doctor?.FullName ?? "غير محدد"
        };
    }
}