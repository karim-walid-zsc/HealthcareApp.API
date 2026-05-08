namespace HealthcareApp.API.Models
{
    /// <summary>
    /// سجل تناول الدواء — المريض يسجّل هل أخذ الدواء أم لا
    /// </summary>
    public class MedicationLog
    {
        public int Id { get; set; }

        /// <summary>تاريخ الجرعة</summary>
        public DateTime LogDate { get; set; } = DateTime.UtcNow;

        /// <summary>هل أخذ المريض الدواء؟</summary>
        public bool IsTaken { get; set; } = false;

        /// <summary>ملاحظة اختيارية من المريض</summary>
        public string Note { get; set; } = string.Empty;

        // ======== Foreign Keys ========
        public int MedicationId { get; set; }
        public string PatientUserId { get; set; } = string.Empty;

        // ======== Navigation Properties ========
        public Medication Medication { get; set; } = null!;
        public User PatientUser { get; set; } = null!;
    }
}