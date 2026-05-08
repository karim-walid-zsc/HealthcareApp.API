namespace HealthcareApp.API.Models
{
    public class Medication
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public string Status { get; set; } = "نشط";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string DoctorNotes { get; set; } = string.Empty;
        public bool TakeWithFood { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PatientProfileId { get; set; }
        public PatientProfile PatientProfile { get; set; } = null!;

        // ======== سجلات التناول ========
        public ICollection<MedicationLog> Logs { get; set; } = new List<MedicationLog>();
    }
}