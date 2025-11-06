namespace OneHealth.Api.Models;

/// <summary>
/// Represents an appointment between a patient and a doctor
/// </summary>
public class Appointment
{
    public int Id { get; set; }
    
    public int PatientId { get; set; }
    
    public int DoctorId { get; set; }
    
    public DateTime AppointmentDate { get; set; }
    
    public required string Reason { get; set; }
    
    public string? Notes { get; set; }
    
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    
    // Navigation properties
    public Patient Patient { get; set; } = null!;
    
    public Doctor Doctor { get; set; } = null!;
}

/// <summary>
/// Status of an appointment
/// </summary>
public enum AppointmentStatus
{
    Scheduled,
    Confirmed,
    Completed,
    Cancelled
}
