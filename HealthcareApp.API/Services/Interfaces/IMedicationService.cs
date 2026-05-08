using HealthcareApp.API.DTOs;

namespace HealthcareApp.API.Services.Interfaces
{
    public interface IMedicationService
    {
        Task<MedicationResponseDto> CreateAsync(CreateMedicationDto dto, string doctorId);
        Task<IEnumerable<MedicationResponseDto>> GetByPatientProfileAsync(int profileId, string userId, string role);
        Task<MedicationResponseDto> UpdateAsync(int id, UpdateMedicationDto dto, string doctorId);
        Task<bool> DeleteAsync(int id, string doctorId);
    }
}