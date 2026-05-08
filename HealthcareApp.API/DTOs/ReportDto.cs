using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.DTOs
{
    public class CreateReportDto
    {
        [Required(ErrorMessage = "عنوان التقرير مطلوب")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "محتوى التقرير مطلوب")]
        public string Content { get; set; } = string.Empty;

        public string ReportType { get; set; } = "متابعة دورية";
        public string UpdatedDiagnosis { get; set; } = string.Empty;
        public string Recommendations { get; set; } = string.Empty;
        public bool IsVisible { get; set; } = true;

        [Required]
        public int PatientProfileId { get; set; }
    }

    public class ReportResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public string UpdatedDiagnosis { get; set; } = string.Empty;
        public string Recommendations { get; set; } = string.Empty;
        public DateTime ReportDate { get; set; }
        public bool IsVisible { get; set; }
        public int PatientProfileId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
    }
}