namespace OneHealth.Api.Models;

/// <summary>
/// Represents a patient in the healthcare system
/// </summary>
public class Patient
{
    public int Id { get; set; }
    
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }
    
    public required string Email { get; set; }
    
    public string? Phone { get; set; }
    
    public DateTime DateOfBirth { get; set; }
    
    // Navigation property - one patient can have many appointments
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
