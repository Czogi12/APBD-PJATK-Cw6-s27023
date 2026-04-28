using WebApplication1.DTOs.Appointments;
using WebApplication1.Enums.Appointments;
using WebApplication1.Interfaces.Repositories;
using WebApplication1.Interfaces.Services;

namespace WebApplication1.Services;

public class AppointmentService(IAppointmentRepository appointmentRepository) : IAppointmentService
{
    public Task<List<AppointmentListDto>> SearchAsync(string? status, string? patientLastName)
        => appointmentRepository.SearchAsync(status, patientLastName);

    public Task<AppointmentDetailsDto?> GetByIdAsync(int idAppointment)
        => appointmentRepository.GetByIdAsync(idAppointment);

    public async Task<(AppointmentCreateStatus Status, AppointmentDetailsDto? Appointment)> CreateAsync(
        CreateAppointmentRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Reason) || dto.Reason.Length > 250)
            return (AppointmentCreateStatus.BadRequest, null);

        if (dto.AppointmentDate <= DateTime.Now)
            return (AppointmentCreateStatus.BadRequest, null);

        var patientActive = await appointmentRepository.IsPatientActiveAsync(dto.IdPatient);
        if (patientActive is null)
            return (AppointmentCreateStatus.NotFound, null);
        if (patientActive == false)
            return (AppointmentCreateStatus.BadRequest, null);

        var doctorActive = await appointmentRepository.IsDoctorActiveAsync(dto.IdDoctor);
        if (doctorActive is null)
            return (AppointmentCreateStatus.NotFound, null);
        if (doctorActive == false)
            return (AppointmentCreateStatus.BadRequest, null);

        if (await appointmentRepository.HasConflictAsync(dto.IdDoctor, dto.AppointmentDate, null))
            return (AppointmentCreateStatus.Conflict, null);

        var newId = await appointmentRepository.CreateAsync(
            dto.IdPatient, dto.IdDoctor, dto.AppointmentDate, dto.Reason);

        var created = await appointmentRepository.GetByIdAsync(newId);
        return (AppointmentCreateStatus.Success, created);
    }

    public async Task<AppointmentUpdateStatus> UpdateAsync(int idAppointment, UpdateAppointmentRequestDto dto)
    {
        var currentStatus = await appointmentRepository.GetStatusAsync(idAppointment);
        if (currentStatus is null)
            return AppointmentUpdateStatus.NotFound;

        if (!Enum.TryParse<AppointmentStatus>(dto.Status, true, out _))
            return AppointmentUpdateStatus.BadRequest;

        var patientActive = await appointmentRepository.IsPatientActiveAsync(dto.IdPatient);
        if (patientActive is null)
            return AppointmentUpdateStatus.NotFound;
        if (patientActive == false)
            return AppointmentUpdateStatus.BadRequest;

        var doctorActive = await appointmentRepository.IsDoctorActiveAsync(dto.IdDoctor);
        if (doctorActive is null)
            return AppointmentUpdateStatus.NotFound;
        if (doctorActive == false)
            return AppointmentUpdateStatus.BadRequest;

        if (string.Equals(currentStatus, AppointmentStatus.Completed.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            var currentDate = await appointmentRepository.GetAppointmentDateAsync(idAppointment);
            if (currentDate != dto.AppointmentDate)
                return AppointmentUpdateStatus.Conflict;
        }

        if (await appointmentRepository.HasConflictAsync(dto.IdDoctor, dto.AppointmentDate, idAppointment))
            return AppointmentUpdateStatus.Conflict;

        var updated = await appointmentRepository.UpdateAsync(
            idAppointment, dto.IdPatient, dto.IdDoctor, dto.AppointmentDate,
            dto.Status, dto.Reason, dto.InternalNotes);

        return updated ? AppointmentUpdateStatus.Success : AppointmentUpdateStatus.NotFound;
    }

    public async Task<AppointmentDeleteStatus> DeleteAsync(int idAppointment)
    {
        var status = await appointmentRepository.GetStatusAsync(idAppointment);
        if (status is null)
            return AppointmentDeleteStatus.NotFound;

        if (string.Equals(status, AppointmentStatus.Completed.ToString(), StringComparison.OrdinalIgnoreCase))
            return AppointmentDeleteStatus.Conflict;

        var deleted = await appointmentRepository.DeleteAsync(idAppointment);
        return deleted ? AppointmentDeleteStatus.Success : AppointmentDeleteStatus.NotFound;
    }
}
