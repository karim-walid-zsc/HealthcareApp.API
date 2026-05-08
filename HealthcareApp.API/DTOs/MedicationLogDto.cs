namespace HealthcareApp.API.DTOs
{
    public class CreateMedicationLogDto
    {
        public int MedicationId { get; set; }
        public bool IsTaken { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime LogDate { get; set; } = DateTime.UtcNow;
    }

    public class MedicationLogResponseDto
    {
        public int Id { get; set; }
        public DateTime LogDate { get; set; }
        public bool IsTaken { get; set; }
        public string Note { get; set; } = string.Empty;
        public int MedicationId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
    }
}