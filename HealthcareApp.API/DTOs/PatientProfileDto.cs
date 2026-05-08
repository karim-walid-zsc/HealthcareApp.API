using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.DTOs
{
    /// <summary>
    /// DTO لإنشاء ملف مريض جديد — يستخدمه الطبيب فقط
    /// </summary>
    public class CreatePatientProfileDto
    {
        [Required(ErrorMessage = "اسم المريض مطلوب")]
        public string PatientName { get; set; } = string.Empty;

        [Range(0, 150, ErrorMessage = "العمر يجب أن يكون بين 0 و 150")]
        public int Age { get; set; }

        public string Gender { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "التشخيص مطلوب")]
        public string Diagnosis { get; set; } = string.Empty;

        public string MedicalHistory { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO للاستجابة — يُرسَل للعميل عند طلب بيانات ملف المريض
    /// يتضمن كود الربط الذي يعطيه الطبيب للمريض
    /// </summary>
    public class PatientProfileResponseDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;

        /// <summary>كود الربط الفريد — يظهر للطبيب فقط ليعطيه للمريض</summary>
        public string ConnectionCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        /// <summary>اسم الطبيب المعالج</summary>
        public string DoctorName { get; set; } = string.Empty;

        /// <summary>هل ارتبط مستخدم مريض بهذا الملف؟</summary>
        public bool HasPatientLinked { get; set; }

        /// <summary>هل ارتبط مراقب بهذا الملف؟</summary>
        public bool HasObserverLinked { get; set; }
    }
}