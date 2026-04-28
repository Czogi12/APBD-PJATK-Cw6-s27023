using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Appointments;

public class UpdateAppointmentRequestDto
{
    [Required]
    public int IdPatient { get; set; }
    [Required]
    public int IdDoctor { get; set; }
    [Required]
    public DateTime AppointmentDate { get; set; }
    [Required]
    [MinLength(1)]
    public required string Status { get; set; }
    [Required]
    [MinLength(1)]
    [MaxLength(250)]
    public required string Reason { get; set; }
    [MaxLength(500)]
    public string? InternalNotes { get; set; }
}
