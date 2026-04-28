using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Appointments;
using WebApplication1.Enums.Appointments;
using WebApplication1.Interfaces.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? patientLastName)
    {
        return Ok(await appointmentService.SearchAsync(status, patientLastName));
    }

    [HttpGet("{idAppointment:int}")]
    public async Task<IActionResult> Get(int idAppointment)
    {
        var appointment = await appointmentService.GetByIdAsync(idAppointment);
        if (appointment is null) return NotFound();
        return Ok(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateAppointmentRequestDto dto)
    {
        var (status, appointment) = await appointmentService.CreateAsync(dto);

        return status switch
        {
            AppointmentCreateStatus.Success => CreatedAtAction(nameof(Get),
                new { idAppointment = appointment!.IdAppointment }, appointment),
            AppointmentCreateStatus.NotFound => NotFound(),
            AppointmentCreateStatus.BadRequest => BadRequest(),
            AppointmentCreateStatus.Conflict => Conflict(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    [HttpPut("{idAppointment:int}")]
    public async Task<IActionResult> Put(int idAppointment, [FromBody] UpdateAppointmentRequestDto dto)
    {
        var status = await appointmentService.UpdateAsync(idAppointment, dto);

        return status switch
        {
            AppointmentUpdateStatus.Success => Ok(await appointmentService.GetByIdAsync(idAppointment)),
            AppointmentUpdateStatus.NotFound => NotFound(),
            AppointmentUpdateStatus.BadRequest => BadRequest(),
            AppointmentUpdateStatus.Conflict => Conflict(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    [HttpDelete("{idAppointment:int}")]
    public async Task<IActionResult> Delete(int idAppointment)
    {
        return await appointmentService.DeleteAsync(idAppointment) switch
        {
            AppointmentDeleteStatus.Success => NoContent(),
            AppointmentDeleteStatus.NotFound => NotFound(),
            AppointmentDeleteStatus.Conflict => Conflict(),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
