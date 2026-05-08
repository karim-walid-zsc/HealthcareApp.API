using HealthcareApp.API.DTOs;

namespace HealthcareApp.API.Services.Interfaces
{
    public interface IMedicationLogService
    {
        Task<MedicationLogResponseDto> LogAsync(CreateMedicationLogDto dto, string patientUserId);
        Task<IEnumerable<MedicationLogResponseDto>> GetLogsAsync(int medicationId, string userId, string role);
    }
}