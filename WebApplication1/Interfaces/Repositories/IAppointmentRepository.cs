using WebApplication1.DTOs.Appointments;

namespace WebApplication1.Interfaces.Repositories;

public interface IAppointmentRepository
{
    Task<List<AppointmentListDto>> SearchAsync(string? status, string? patientLastName);
    Task<AppointmentDetailsDto?> GetByIdAsync(int idAppointment);
    Task<int> CreateAsync(int idPatient, int idDoctor, DateTime appointmentDate, string reason);
    Task<bool> UpdateAsync(int idAppointment, int idPatient, int idDoctor, DateTime appointmentDate,
        string status, string reason, string? internalNotes);
    Task<bool> DeleteAsync(int idAppointment);
    Task<bool?> IsPatientActiveAsync(int idPatient);
    Task<bool?> IsDoctorActiveAsync(int idDoctor);
    Task<bool> HasConflictAsync(int idDoctor, DateTime appointmentDate, int? excludeAppointmentId);
    Task<string?> GetStatusAsync(int idAppointment);
    Task<DateTime?> GetAppointmentDateAsync(int idAppointment);
}
