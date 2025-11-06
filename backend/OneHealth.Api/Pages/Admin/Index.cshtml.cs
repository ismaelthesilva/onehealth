using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OneHealth.Api.Data;
using OneHealth.Api.Models;

namespace OneHealth.Api.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ApplicationDbContext context, ILogger<IndexModel> logger)
    {
        _context = context;
        _logger = logger;
    }

    public List<Appointment> Appointments { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public int TotalAppointments { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalPatients { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            Doctors = await _context.Doctors
                .Include(d => d.Appointments)
                .ToListAsync();

            TotalAppointments = await _context.Appointments.CountAsync();
            TotalDoctors = await _context.Doctors.CountAsync();
            TotalPatients = await _context.Patients.CountAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading admin dashboard data");
        }
    }

    public async Task<IActionResult> OnPostAsync(int appointmentId)
    {
        try
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment != null)
            {
                appointment.Status = AppointmentStatus.Completed;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Appointment {AppointmentId} marked as completed", appointmentId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating appointment status");
        }

        return RedirectToPage();
    }
}
