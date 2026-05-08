using HealthcareApp.API.DTOs;

namespace HealthcareApp.API.Services.Interfaces
{
    public interface IReportService
    {
        Task<ReportResponseDto> CreateAsync(CreateReportDto dto, string doctorId);
        Task<IEnumerable<ReportResponseDto>> GetByPatientProfileAsync(int profileId, string userId, string role);
        Task<bool> DeleteAsync(int id, string doctorId);
    }
}