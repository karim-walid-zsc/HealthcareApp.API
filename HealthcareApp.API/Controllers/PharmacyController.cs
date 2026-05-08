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
    public class PharmacyController : ControllerBase
    {
        private readonly IPharmacyService _service;
        public PharmacyController(IPharmacyService service) => _service = service;

        // الطبيب يجيب صيدلياته
        // المريض والمراقب يجيبوا صيدليات طبيبهم
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var userId = JwtHelper.GetUserId(User)!;
                var role = JwtHelper.GetUserRole(User)!;

                IEnumerable<PharmacyResponseDto> result;

                if (role == "Doctor")
                    result = await _service.GetByDoctorAsync(userId);
                else
                    result = await _service.GetByPatientAsync(userId, role);

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // الطبيب فقط يضيف
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreatePharmacyDto dto)
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.CreateAsync(dto, doctorId);
            return Ok(new { success = true, message = "تم إضافة الصيدلية", data = result });
        }

        // الطبيب فقط يحذف صيدلياته
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.DeleteAsync(id, doctorId);
            if (!result)
                return NotFound(new { success = false, message = "الصيدلية غير موجودة" });

            return Ok(new { success = true, message = "تم حذف الصيدلية" });
        }
    }
}