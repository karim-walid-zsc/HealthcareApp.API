using HealthcareApp.API.DTOs.Auth;

namespace HealthcareApp.API.Services.Interfaces
{
    /// <summary>
    /// واجهة خدمة المصادقة — تعريف العقد (Contract)
    /// نستخدم الواجهة لفصل التعريف عن التنفيذ (Dependency Injection Pattern)
    /// </summary>
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}