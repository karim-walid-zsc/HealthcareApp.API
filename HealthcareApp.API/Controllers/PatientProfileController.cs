using HealthcareApp.API.DTOs;
using HealthcareApp.API.Helpers;
using HealthcareApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareApp.API.Controllers
{
    /// <summary>
    /// متحكم ملفات المرضى
    /// [Authorize] → يتطلب JWT Token صالح لجميع العمليات
    /// بعض العمليات محصورة بالأطباء فقط عبر [Authorize(Roles = "Doctor")]
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ← جميع الـ Endpoints تحتاج مصادقة
    [Produces("application/json")]
    public class PatientProfileController : ControllerBase
    {
        private readonly IPatientProfileService _service;

        public PatientProfileController(IPatientProfileService service)
        {
            _service = service;
        }

        /// <summary>
        /// POST api/patientprofile
        /// إنشاء ملف مريض جديد — الطبيب فقط
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreatePatientProfileDto dto)
        {
            try
            {
                var doctorId = JwtHelper.GetUserId(User)!;
                var result = await _service.CreateAsync(dto, doctorId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id },
                    new { success = true, message = "تم إنشاء ملف المريض بنجاح", data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// GET api/patientprofile/{id}
        /// عرض ملف مريض محدد — بصلاحيات مختلفة
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var userId = JwtHelper.GetUserId(User)!;
                var role = JwtHelper.GetUserRole(User)!;
                var result = await _service.GetByIdAsync(id, userId, role);
                return Ok(new { success = true, data = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
        }

        /// <summary>
        /// GET api/patientprofile/my-patients
        /// قائمة مرضى الطبيب — الطبيب فقط
        /// </summary>
        [HttpGet("my-patients")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetMyPatients()
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.GetByDoctorAsync(doctorId);
            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// GET api/patientprofile/my-profile
        /// ملف المستخدم الشخصي — للمريض والمراقب
        /// </summary>
        [HttpGet("my-profile")]
        [Authorize(Roles = "Patient,Observer")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                var userId = JwtHelper.GetUserId(User)!;
                var role = JwtHelper.GetUserRole(User)!;
                var result = await _service.GetMyProfileAsync(userId, role);
                return Ok(new { success = true, data = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// DELETE api/patientprofile/{id}
        /// حذف ناعم للملف — الطبيب فقط
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctorId = JwtHelper.GetUserId(User)!;
            var result = await _service.DeleteAsync(id, doctorId);
            if (!result)
                return NotFound(new { success = false, message = "الملف غير موجود أو لا ينتمي إليك" });

            return Ok(new { success = true, message = "تم أرشفة ملف المريض بنجاح" });
        }
    }
}