using HealthcareApp.API.DTOs;
using HealthcareApp.API.Helpers;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _service;

        public ReportController(IReportService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreateReportDto dto)
        {
            try
            {
                var doctorId = JwtHelper.GetUserId(User)!;
                var result = await _service.CreateAsync(dto, doctorId);
                return Ok(new { success = true, message = "تم إنشاء التقرير بنجاح", data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("profile/{profileId:int}")]
        public async Task<IActionResult> GetByProfile(int profileId)
        {
            try
            {
                var userId = JwtHelper.GetUserId(User)!;
                var role = JwtHelper.GetUserRole(User)!;
                var result = await _service.GetByPatientProfileAsync(profileId, userId, role);
                return Ok(new { success = true, data = result });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.DeleteAsync(id, doctorId);
            if (!result)
                return NotFound(new { success = false, message = "التقرير غير موجود" });

            return Ok(new { success = true, message = "تم حذف التقرير بنجاح" });
        }
    }
}