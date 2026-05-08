namespace HealthcareApp.API.Models
{
    /// <summary>
    /// ملف المريض — القلب النابض للنظام
    /// يُنشئه الطبيب ويولّد كود ربط فريد يستخدمه المريض والمراقب للتسجيل
    /// </summary>
    public class PatientProfile
    {
        public int Id { get; set; }

        /// <summary>اسم المريض كما يُدخله الطبيب</summary>
        public string PatientName { get; set; } = string.Empty;

        /// <summary>العمر</summary>
        public int Age { get; set; }

        /// <summary>الجنس: ذكر / أنثى</summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>رقم الهاتف</summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>العنوان</summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>التشخيص الطبي</summary>
        public string Diagnosis { get; set; } = string.Empty;

        /// <summary>الأمراض المزمنة أو التاريخ المرضي</summary>
        public string MedicalHistory { get; set; } = string.Empty;

        /// <summary>الحساسية من أدوية أو مواد معينة</summary>
        public string Allergies { get; set; } = string.Empty;

        /// <summary>
        /// كود الربط الفريد — يُولَّد تلقائياً عند إنشاء الملف
        /// يستخدمه المريض والمراقب للتسجيل والربط بهذا الملف
        /// </summary>
        public string ConnectionCode { get; set; } = string.Empty;

        /// <summary>تاريخ إنشاء الملف</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>هل الملف نشط؟</summary>
        public bool IsActive { get; set; } = true;

        // ======== Foreign Keys ========

        /// <summary>معرّف الطبيب الذي أنشأ هذا الملف</summary>
        public string DoctorId { get; set; } = string.Empty;

        /// <summary>
        /// معرّف المريض المرتبط — يُضاف بعد تسجيل المريض باستخدام كود الربط
        /// Nullable لأن الملف يُنشأ أولاً قبل تسجيل المريض
        /// </summary>
        public string? PatientUserId { get; set; }

        /// <summary>
        /// معرّف المراقب المرتبط — يُضاف بعد تسجيل المراقب باستخدام كود الربط
        /// Nullable لأن المراقب قد لا يكون موجوداً دائماً
        /// </summary>
        public string? ObserverUserId { get; set; }

        // ======== Navigation Properties ========
        public User Doctor { get; set; } = null!;
        public User? PatientUser { get; set; }
        public User? ObserverUser { get; set; }

        /// <summary>قائمة الأدوية المرتبطة بهذا الملف</summary>
        public ICollection<Medication> Medications { get; set; } = new List<Medication>();

        /// <summary>قائمة التقارير المرتبطة بهذا الملف</summary>
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}