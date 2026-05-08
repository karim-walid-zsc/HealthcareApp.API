using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.DTOs
{
    public class CreatePharmacyDto
    {
        [Required(ErrorMessage = "اسم الصيدلية مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب")]
        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool HasDelivery { get; set; } = false;
        public string Notes { get; set; } = string.Empty;
    }

    public class PharmacyResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool HasDelivery { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}