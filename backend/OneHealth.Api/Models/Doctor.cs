namespace OneHealth.Api.Models;

/// <summary>
/// Represents a doctor in the healthcare system
/// </summary>
public class Doctor
{
    public int Id { get; set; }
    
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }
    
    public required string Specialization { get; set; }
    
    public required string Email { get; set; }
    
    public string? Phone { get; set; }
    
    // Navigation property - one doctor can have many appointments
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
