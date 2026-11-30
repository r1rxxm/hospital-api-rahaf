using HospitalApi.DTOs.Prescriptions;
using HospitalApi.Services.Interfaces;
using HospitalApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]

[Authorize(Roles = Roles.AdminOrDoctor)]
[Route("api")]
public class PrescriptionController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionController(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    // All prescriptions written during one appointment.
    [HttpGet("appointments/{appointmentId:int}/prescriptions")]
    public async Task<IActionResult> GetByAppointment(int appointmentId)
    {
        var prescriptions = await _prescriptionService
            .GetByAppointmentAsync(appointmentId);

        return Ok(prescriptions);
    }

    // Write a prescription for an appointment.
    [HttpPost("appointments/{appointmentId:int}/prescriptions")]
    public async Task<IActionResult> Create(
        int appointmentId,
        CreatePrescriptionDto dto)
    {
        var prescription = await _prescriptionService
            .CreateAsync(appointmentId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = prescription.Id },
            prescription);
    }

    // A patient's medication history across all visits.
    [HttpGet("patients/{patientId:int}/prescriptions")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var prescriptions = await _prescriptionService
            .GetByPatientAsync(patientId);

        return Ok(prescriptions);
    }

    [HttpGet("prescriptions/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var prescription = await _prescriptionService.GetByIdAsync(id);

        if (prescription is null)
            return NotFound();

        return Ok(prescription);
    }

    [HttpPut("prescriptions/{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdatePrescriptionDto dto)
    {
        var updated = await _prescriptionService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("prescriptions/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _prescriptionService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}