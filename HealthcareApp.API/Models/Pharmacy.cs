using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.API.Models
{
    public class Pharmacy
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool HasDelivery { get; set; } = false;
        public string Notes { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ======== ربط الصيدلية بالطبيب ========
        public string DoctorId { get; set; } = string.Empty;
        public User Doctor { get; set; } = null!;
    }
}