using HospitalApi.DTOs;
using HospitalApi.DTOs.Appointments;
using HospitalApi.Services.Interfaces;
using HospitalApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]

[Authorize]
[Route("api/appointments")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // GET /api/appointments
    // Optional filters: doctorId, patientId, date
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? doctorId,
        [FromQuery] int? patientId,
        [FromQuery] DateOnly? date,
        [FromQuery] PagingQuery paging)
    {
        // date is an OPTIONAL filter here: leave it out to list every date.
        // Paging is validated by PagingQuery (400 + ProblemDetails if invalid).
        var appointments = await _appointmentService.GetAllAsync(
            doctorId,
            patientId,
            date,
            paging.Page,
            paging.PageSize);

        return Ok(appointments);
    }

    // GET /api/appointments/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);

        if (appointment is null)
            return NotFound();

        return Ok(appointment);
    }

    // POST /api/appointments
    [Authorize(Roles = Roles.AdminOrReceptionist)]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateAppointmentDto dto)
    {
        var appointment = await _appointmentService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = appointment.Id },
            appointment);
    }

    // PATCH /api/appointments/{id}/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateAppointmentStatusDto dto)
    {
        var updated = await _appointmentService.UpdateStatusAsync(
            id,
            dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }
}