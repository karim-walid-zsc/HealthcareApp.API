using HealthcareApp.API.DTOs.Auth;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareApp.API.Controllers
{
    /// <summary>
    /// متحكم المصادقة — نقاط النهاية للتسجيل وتسجيل الدخول
    /// لا يحتاج مصادقة مسبقة (AllowAnonymous ضمنياً لعدم وجود [Authorize])
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// POST api/auth/register
        /// تسجيل مستخدم جديد (طبيب، مريض، أو مراقب)
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                return Ok(new { success = true, message = "تم إنشاء الحساب بنجاح", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// POST api/auth/login
        /// تسجيل الدخول والحصول على JWT Token
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(new { success = true, message = "تم تسجيل الدخول بنجاح", data = result });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
        }
    }
}