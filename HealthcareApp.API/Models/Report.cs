namespace HealthcareApp.API.Models
{
    /// <summary>
    /// نموذج التقرير الطبي — يكتبه الطبيب لتوثيق حالة المريض
    /// يمكن للمريض والمراقب الاطلاع على التقارير الخاصة بهم
    /// </summary>
    public class Report
    {
        public int Id { get; set; }

        /// <summary>عنوان التقرير</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>محتوى التقرير التفصيلي — مكتوب بالعربية</summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// نوع التقرير: متابعة دورية، طارئ، ختامي، إلخ
        /// </summary>
        public string ReportType { get; set; } = string.Empty;

        /// <summary>التشخيص المحدّث في هذا التقرير</summary>
        public string UpdatedDiagnosis { get; set; } = string.Empty;

        /// <summary>التوصيات والإرشادات للمريض</summary>
        public string Recommendations { get; set; } = string.Empty;

        /// <summary>تاريخ كتابة التقرير</summary>
        public DateTime ReportDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// هل التقرير مرئي للمريض والمراقب؟
        /// يتيح للطبيب التحكم في ما يُشارَك
        /// </summary>
        public bool IsVisible { get; set; } = true;

        // ======== Foreign Keys ========
        public int PatientProfileId { get; set; }

        /// <summary>الطبيب كاتب التقرير</summary>
        public string DoctorId { get; set; } = string.Empty;

        // ======== Navigation Properties ========
        public PatientProfile PatientProfile { get; set; } = null!;
        public User Doctor { get; set; } = null!;
    }
}