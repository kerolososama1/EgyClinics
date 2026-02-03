using EgyClinics.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Data
{
    public class EgyClinicsDbContext:IdentityDbContext<ApplicationUser>
    {
        public EgyClinicsDbContext(DbContextOptions<EgyClinicsDbContext> options) : base(options)
        {
        }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<DoctorWorkingHours> DoctorWorkingHours { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<DoctorDayOff> DoctorDaysOff { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
               //Clinic
            modelBuilder.Entity<Clinic>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Clinic>()
                .Property(c => c.Phone)
                .HasMaxLength(20);

               //Doctor
            modelBuilder.Entity<Doctor>()
                .Property(d => d.FName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.LName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.Phone)
                .HasMaxLength(20);

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(d => d.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.User)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.UserId)
                .IsUnique();

            //Patient
            modelBuilder.Entity<Patient>()
                .Property(p => p.FName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Patient>()
                .Property(p => p.LName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Patient>()
                .Property(p => p.Phone)
                .HasMaxLength(20);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.UserId)
                .IsUnique();

               //DoctorWorkingHours
            modelBuilder.Entity<DoctorWorkingHours>()
                .HasOne(dwh => dwh.Doctor)
                .WithMany(d => d.DoctorWorkingHours)
                .HasForeignKey(dwh => dwh.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DoctorWorkingHours>()
                .HasIndex(dwh => new { dwh.DoctorId, dwh.DaysOfWeek });

               //Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

           
            // Prevent Double Booking
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.AppointmentTime })
                .IsUnique();

               //Payment
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Payment>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Payment>()
                .Property(p => p.PaymentMethods)
                .HasConversion<string>();

            modelBuilder.Entity<Payment>()
               .HasOne(p => p.Appointment)
               .WithOne(a => a.Payment)
               .HasForeignKey<Payment>(p => p.AppointmentId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.AppointmentId);

               //Report
            modelBuilder.Entity<Report>()
                .Property(r => r.Description)
                .IsRequired();

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Doctor)
                .WithMany(d => d.Reports)
                .HasForeignKey(r => r.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Patient)
                .WithOne(p => p.Report)
                .HasForeignKey<Report>(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasIndex(r => r.PatientId)
                .IsUnique();
            modelBuilder.Entity<DoctorDayOff>(entity =>
            {
                entity.ToTable("DoctorDaysOff");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Date)
                      .IsRequired();

                entity.Property(x => x.Reason)
                      .HasMaxLength(250);

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(x => x.Doctor)
                      .WithMany(d => d.doctorDayOffs)
                      .HasForeignKey(x => x.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => new { x.DoctorId, x.Date })
                      .IsUnique();
            });
        }

    }
}
