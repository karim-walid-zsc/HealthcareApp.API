using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.DTOs
{
    public class CreateMedicationDto
    {
        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الجرعة مطلوبة")]
        public string Dosage { get; set; } = string.Empty;

        [Required(ErrorMessage = "جدول الجرعات مطلوب")]
        public string Schedule { get; set; } = string.Empty;

        public string Status { get; set; } = "نشط";
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public string DoctorNotes { get; set; } = string.Empty;
        public bool TakeWithFood { get; set; } = false;

        [Required]
        public int PatientProfileId { get; set; }
    }

    public class UpdateMedicationDto
    {
        public string? Status { get; set; }
        public string? DoctorNotes { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class MedicationResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string DoctorNotes { get; set; } = string.Empty;
        public bool TakeWithFood { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PatientProfileId { get; set; }
        public string PatientName { get; set; } = string.Empty;
    }
}