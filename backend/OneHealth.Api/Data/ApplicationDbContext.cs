using Microsoft.EntityFrameworkCore;
using OneHealth.Api.Models;

namespace OneHealth.Api.Data;

/// <summary>
/// Database context for OneHealth application
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Doctor> Doctors { get; set; } = null!;
    public DbSet<Patient> Patients { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Doctor entity
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Specialization).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        // Configure Patient entity
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.DateOfBirth).IsRequired();
        });

        // Configure Appointment entity
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Status).IsRequired();

            // Configure relationships
            entity.HasOne(e => e.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Doctors
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor
            {
                Id = 1,
                FirstName = "Sarah",
                LastName = "Smith",
                Specialization = "General Practice",
                Email = "dr.smith@onehealth.com",
                Phone = "+64 21 123 4567"
            },
            new Doctor
            {
                Id = 2,
                FirstName = "Michael",
                LastName = "Jones",
                Specialization = "Cardiology",
                Email = "dr.jones@onehealth.com",
                Phone = "+64 21 234 5678"
            }
        );

        // Seed Patients
        modelBuilder.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+64 21 345 6789",
                DateOfBirth = new DateTime(1985, 5, 15)
            },
            new Patient
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Wilson",
                Email = "jane.wilson@example.com",
                Phone = "+64 21 456 7890",
                DateOfBirth = new DateTime(1990, 8, 22)
            }
        );

        // Seed Appointments
        modelBuilder.Entity<Appointment>().HasData(
            new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(2).Date.AddHours(10),
                Reason = "Annual checkup",
                Status = AppointmentStatus.Scheduled
            },
            new Appointment
            {
                Id = 2,
                PatientId = 2,
                DoctorId = 2,
                AppointmentDate = DateTime.Now.AddDays(3).Date.AddHours(14),
                Reason = "Cardiology consultation",
                Status = AppointmentStatus.Confirmed
            },
            new Appointment
            {
                Id = 3,
                PatientId = 1,
                DoctorId = 2,
                AppointmentDate = DateTime.Now.AddDays(-5).Date.AddHours(11),
                Reason = "Follow-up visit",
                Status = AppointmentStatus.Completed
            }
        );
    }
}
