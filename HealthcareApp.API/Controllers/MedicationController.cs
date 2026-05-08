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
    public class MedicationController : ControllerBase
    {
        private readonly IMedicationService _service;

        public MedicationController(IMedicationService service) => _service = service;

        /// <summary>POST api/medication — إضافة دواء جديد</summary>
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreateMedicationDto dto)
        {
            try
            {
                var doctorId = JwtHelper.GetUserId(User)!;
                var result = await _service.CreateAsync(dto, doctorId);
                return Ok(new { success = true, message = "تم إضافة الدواء بنجاح", data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>GET api/medication/profile/{profileId} — أدوية مريض معين</summary>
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
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
        }

        /// <summary>PUT api/medication/{id} — تحديث حالة الدواء</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicationDto dto)
        {
            try
            {
                var doctorId = JwtHelper.GetUserId(User)!;
                var result = await _service.UpdateAsync(id, dto, doctorId);
                return Ok(new { success = true, message = "تم تحديث الدواء بنجاح", data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>DELETE api/medication/{id} — حذف دواء</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.DeleteAsync(id, doctorId);
            if (!result)
                return NotFound(new { success = false, message = "الدواء غير موجود" });

            return Ok(new { success = true, message = "تم حذف الدواء بنجاح" });
        }
    }
}