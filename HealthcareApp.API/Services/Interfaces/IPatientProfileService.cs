using HealthcareApp.API.DTOs;

namespace HealthcareApp.API.Services.Interfaces
{
    public interface IPatientProfileService
    {
        Task<PatientProfileResponseDto> CreateAsync(CreatePatientProfileDto dto, string doctorId);
        Task<PatientProfileResponseDto> GetByIdAsync(int id, string userId, string role);
        Task<IEnumerable<PatientProfileResponseDto>> GetByDoctorAsync(string doctorId);
        Task<PatientProfileResponseDto> GetMyProfileAsync(string userId, string role);
        Task<bool> DeleteAsync(int id, string doctorId);
    }
}