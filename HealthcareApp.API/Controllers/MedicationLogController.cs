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
    public class MedicationLogController : ControllerBase
    {
        private readonly IMedicationLogService _service;
        public MedicationLogController(IMedicationLogService service) => _service = service;

        // المريض فقط يسجّل
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> Log([FromBody] CreateMedicationLogDto dto)
        {
            try
            {
                var patientUserId = JwtHelper.GetUserId(User)!;
                var result = await _service.LogAsync(dto, patientUserId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // الجميع يشوف السجل (بصلاحياتهم)
        [HttpGet("medication/{medicationId:int}")]
        public async Task<IActionResult> GetLogs(int medicationId)
        {
            try
            {
                var userId = JwtHelper.GetUserId(User)!;
                var role = JwtHelper.GetUserRole(User)!;
                var result = await _service.GetLogsAsync(medicationId, userId, role);
                return Ok(new { success = true, data = result });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}