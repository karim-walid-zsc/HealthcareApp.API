using HealthcareApp.API.Data;
using HealthcareApp.API.DTOs;
using HealthcareApp.API.Models;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Services
{
    /// <summary>
    /// كل طبيب يرى صيدلياته فقط
    /// المريض والمراقب يرون صيدليات طبيبهم فقط
    /// </summary>
    public class PharmacyService : IPharmacyService
    {
        private readonly AppDbContext _db;
        public PharmacyService(AppDbContext db) => _db = db;

        // الطبيب يضيف صيدلية باسمه
        public async Task<PharmacyResponseDto> CreateAsync(
            CreatePharmacyDto dto, string doctorId)
        {
            var pharmacy = new Pharmacy
            {
                Name = dto.Name,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                WorkingHours = dto.WorkingHours,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                HasDelivery = dto.HasDelivery,
                Notes = dto.Notes,
                DoctorId = doctorId
            };

            _db.Pharmacies.Add(pharmacy);
            await _db.SaveChangesAsync();
            return MapToDto(pharmacy);
        }

        // الطبيب يرى صيدلياته فقط
        public async Task<IEnumerable<PharmacyResponseDto>> GetByDoctorAsync(
            string doctorId)
        {
            return await _db.Pharmacies
                .Where(p => p.DoctorId == doctorId && p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        // المريض/المراقب يرى صيدليات طبيبه
        public async Task<IEnumerable<PharmacyResponseDto>> GetByPatientAsync(
            string userId, string role)
        {
            // نجيب doctorId من ملف المريض
            PatientProfile? profile = null;

            if (role == "Patient")
                profile = await _db.PatientProfiles
                    .FirstOrDefaultAsync(p => p.PatientUserId == userId);
            else if (role == "Observer")
                profile = await _db.PatientProfiles
                    .FirstOrDefaultAsync(p => p.ObserverUserId == userId);

            if (profile == null)
                throw new KeyNotFoundException("لم يتم ربط حسابك بملف مريض");

            return await _db.Pharmacies
                .Where(p => p.DoctorId == profile.DoctorId && p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id, string doctorId)
        {
            var pharmacy = await _db.Pharmacies
                .FirstOrDefaultAsync(p => p.Id == id && p.DoctorId == doctorId);
            if (pharmacy == null) return false;

            pharmacy.IsActive = false;
            await _db.SaveChangesAsync();
            return true;
        }

        private static PharmacyResponseDto MapToDto(Pharmacy p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Address = p.Address,
            PhoneNumber = p.PhoneNumber,
            WorkingHours = p.WorkingHours,
            Latitude = p.Latitude,
            Longitude = p.Longitude,
            HasDelivery = p.HasDelivery,
            Notes = p.Notes,
            IsActive = p.IsActive
        };
    }
}