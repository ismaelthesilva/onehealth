using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneHealth.Api.Data;
using OneHealth.Api.Models;

namespace OneHealth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(ApplicationDbContext context, ILogger<AppointmentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all appointments
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments()
    {
        try
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            return Ok(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching appointments");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get appointment by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Appointment>> GetAppointment(int id)
    {
        try
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound($"Appointment with ID {id} not found");
            }

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching appointment {AppointmentId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create a new appointment
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Appointment>> CreateAppointment(CreateAppointmentRequest request)
    {
        try
        {
            // Validate patient exists
            var patient = await _context.Patients.FindAsync(request.PatientId);
            if (patient == null)
            {
                return BadRequest($"Patient with ID {request.PatientId} not found");
            }

            // Validate doctor exists
            var doctor = await _context.Doctors.FindAsync(request.DoctorId);
            if (doctor == null)
            {
                return BadRequest($"Doctor with ID {request.DoctorId} not found");
            }

            // Check for scheduling conflicts
            var hasConflict = await _context.Appointments
                .AnyAsync(a => a.DoctorId == request.DoctorId &&
                              a.AppointmentDate == request.AppointmentDate &&
                              a.Status != AppointmentStatus.Cancelled);

            if (hasConflict)
            {
                return BadRequest("Doctor already has an appointment at this time");
            }

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate,
                Reason = request.Reason,
                Notes = request.Notes,
                Status = AppointmentStatus.Scheduled
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            await _context.Entry(appointment)
                .Reference(a => a.Patient)
                .LoadAsync();
            await _context.Entry(appointment)
                .Reference(a => a.Doctor)
                .LoadAsync();

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating appointment");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update appointment status
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<Appointment>> UpdateAppointmentStatus(int id, [FromBody] AppointmentStatus status)
    {
        try
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound($"Appointment with ID {id} not found");
            }

            appointment.Status = status;
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            await _context.Entry(appointment)
                .Reference(a => a.Patient)
                .LoadAsync();
            await _context.Entry(appointment)
                .Reference(a => a.Doctor)
                .LoadAsync();

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating appointment status");
            return StatusCode(500, "Internal server error");
        }
    }
}

/// <summary>
/// Request model for creating an appointment
/// </summary>
public class CreateAppointmentRequest
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public required string Reason { get; set; }
    public string? Notes { get; set; }
}
