using WebApplication1.DTOs.Appointments;
using WebApplication1.Enums.Appointments;

namespace WebApplication1.Interfaces.Services;

public interface IAppointmentService
{
    Task<List<AppointmentListDto>> SearchAsync(string? status, string? patientLastName);
    Task<AppointmentDetailsDto?> GetByIdAsync(int idAppointment);
    Task<(AppointmentCreateStatus Status, AppointmentDetailsDto? Appointment)> CreateAsync(
        CreateAppointmentRequestDto dto);
    Task<AppointmentUpdateStatus> UpdateAsync(int idAppointment, UpdateAppointmentRequestDto dto);
    Task<AppointmentDeleteStatus> DeleteAsync(int idAppointment);
}
