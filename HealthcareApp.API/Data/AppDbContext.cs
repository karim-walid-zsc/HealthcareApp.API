using HealthcareApp.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.API.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
        public DbSet<Medication> Medications => Set<Medication>();
        public DbSet<MedicationLog> MedicationLogs => Set<MedicationLog>();
        public DbSet<Report> Reports => Set<Report>();
        public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ======== PatientProfile ========
            builder.Entity<PatientProfile>(entity =>
            {
                entity.HasIndex(p => p.ConnectionCode).IsUnique();

                entity.HasOne(p => p.Doctor)
                      .WithMany(u => u.CreatedPatientProfiles)
                      .HasForeignKey(p => p.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.PatientUser)
                      .WithOne(u => u.LinkedPatientProfile)
                      .HasForeignKey<PatientProfile>(p => p.PatientUserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(p => p.ObserverUser)
                      .WithOne(u => u.ObservedPatientProfile)
                      .HasForeignKey<PatientProfile>(p => p.ObserverUserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.Property(p => p.PatientName).HasMaxLength(200);
                entity.Property(p => p.Diagnosis).HasMaxLength(1000);
                entity.Property(p => p.MedicalHistory).HasMaxLength(2000);
                entity.Property(p => p.Allergies).HasMaxLength(500);
                entity.Property(p => p.ConnectionCode).HasMaxLength(20);
            });

            // ======== Medication ========
            builder.Entity<Medication>(entity =>
            {
                entity.HasOne(m => m.PatientProfile)
                      .WithMany(p => p.Medications)
                      .HasForeignKey(m => m.PatientProfileId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(m => m.Name).HasMaxLength(200);
                entity.Property(m => m.DoctorNotes).HasMaxLength(1000);
            });

            // ======== MedicationLog ========
            builder.Entity<MedicationLog>(entity =>
            {
                entity.HasOne(l => l.Medication)
                      .WithMany(m => m.Logs)
                      .HasForeignKey(l => l.MedicationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.PatientUser)
                      .WithMany()
                      .HasForeignKey(l => l.PatientUserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ======== Report ========
            builder.Entity<Report>(entity =>
            {
                entity.HasOne(r => r.PatientProfile)
                      .WithMany(p => p.Reports)
                      .HasForeignKey(r => r.PatientProfileId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Doctor)
                      .WithMany()
                      .HasForeignKey(r => r.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(r => r.Content).HasMaxLength(5000);
                entity.Property(r => r.Recommendations).HasMaxLength(2000);
            });

            // ======== Pharmacy — مرتبطة بالطبيب ========
            builder.Entity<Pharmacy>(entity =>
            {
                entity.HasOne(p => p.Doctor)
                      .WithMany()
                      .HasForeignKey(p => p.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict); // ← غيّرناها من Cascade لـ Restrict
            });

            builder.Entity<User>().ToTable("Users");
        }
    }
}