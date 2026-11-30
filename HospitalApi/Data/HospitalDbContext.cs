using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
       : base(options)
        {
        }

        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //no-double-booking guaranteed by the db
            //a doctor can have only one ACTIVE (Booked / CheckedIn) appointment per start time.
            //Cancelled / NoShow / Completed rows are ignored by the filter, so a freed slot can be booked again.
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.StartTime })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0 AND [AppointmentStatus] IN (N'Booked', N'CheckedIn')")
                .HasDatabaseName("UX_Appointments_Doctor_StartTime_Active");
            //unique patient mrn
            modelBuilder.Entity<Patient>().HasIndex(p => p.MRN).IsUnique();

            //from here we set up relationships between tables
            //Doctor one dept, dept many doctors
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Department)
                .WithMany(dep => dep.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            //Doctor many appointments, appointment one doctor
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            //Patient many appointments, appointment one patient
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            //Appointment many prescriptions, prescription one appointment
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Appointment)
                .WithMany(a => a.Prescriptions)
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            //--------------------------------------------------------------
            //Storing enum values as strings in the database instead of integers
            modelBuilder.Entity<Appointment>()
            .Property(a => a.AppointmentStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

            //soft delete filters for all entities:
            modelBuilder.Entity<Department>()
            .HasQueryFilter(d => !d.IsDeleted);

            modelBuilder.Entity<Doctor>()
                .HasQueryFilter(d => !d.IsDeleted);

            modelBuilder.Entity<Patient>()
                .HasQueryFilter(p => !p.IsDeleted);

            modelBuilder.Entity<Appointment>()
                .HasQueryFilter(a => !a.IsDeleted);

            modelBuilder.Entity<Prescription>()
                .HasQueryFilter(p => !p.IsDeleted);

            //login accounts: unique username, role stored as text, soft delete like everything else
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(50);
                entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
                entity.HasQueryFilter(u => !u.IsDeleted);
            });
        }

        public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = null;
                    entry.Entity.IsDeleted = false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}