using HealthcareApp.API.DTOs;

namespace HealthcareApp.API.Services.Interfaces
{
    public interface IPharmacyService
    {
        Task<PharmacyResponseDto> CreateAsync(CreatePharmacyDto dto, string doctorId);
        Task<IEnumerable<PharmacyResponseDto>> GetByDoctorAsync(string doctorId);
        Task<IEnumerable<PharmacyResponseDto>> GetByPatientAsync(string userId, string role);
        Task<bool> DeleteAsync(int id, string doctorId);
    }
}