using HospitalApi.Data;
using HospitalApi.DTOs.Appointments;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HospitalApi.Tests;

// Appt status change should follow this seuqnece: Booked -> CheckedIn / Cancelled / NoShow,  CheckedIn -> Completed,  only
public class AppointmentStatusFlowTests : IDisposable
{
    private readonly HospitalDbContext _context = TestDb.Create();
    private readonly AppointmentService _service;
    private readonly Doctor _doctor;
    private readonly Patient _patient;

    public AppointmentStatusFlowTests()
    {
        _service = new AppointmentService(_context);
        _doctor = TestData.AddDoctor(_context);
        _patient = TestData.AddPatient(_context);
    }

    public void Dispose() => _context.Dispose();

    [Theory]
    [InlineData(AppointmentStatus.Booked, "CheckedIn")]
    [InlineData(AppointmentStatus.Booked, "Cancelled")]
    [InlineData(AppointmentStatus.Booked, "NoShow")]
    [InlineData(AppointmentStatus.CheckedIn, "Completed")]
    public async Task UpdateStatusAsync_AllowedTransition_ChangesTheStatus(
        AppointmentStatus currentStatus, string newStatus)
    {
        var appointment = TestData.AddAppointment(
            _context, _doctor, _patient, TestTimes.NextWorkingDay(9), currentStatus);

        var updated = await _service.UpdateStatusAsync(
            appointment.Id, new UpdateAppointmentStatusDto { Status = newStatus });

        Assert.True(updated);
        var saved = await _context.Appointments.AsNoTracking().SingleAsync(a => a.Id == appointment.Id);
        Assert.Equal(newStatus, saved.AppointmentStatus.ToString());
    }

    [Theory]
    [InlineData(AppointmentStatus.Completed, "Booked")]     // going backwards
    [InlineData(AppointmentStatus.Cancelled, "CheckedIn")]  // reviving a cancelled visit
    [InlineData(AppointmentStatus.Booked, "Completed")]     // skipping the check-in
    [InlineData(AppointmentStatus.NoShow, "Completed")]     // patient never came
    public async Task UpdateStatusAsync_ForbiddenTransition_ThrowsConflictAndKeepsTheStatus(
        AppointmentStatus currentStatus, string newStatus)
    {
        var appointment = TestData.AddAppointment(
            _context, _doctor, _patient, TestTimes.NextWorkingDay(9), currentStatus);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                appointment.Id, new UpdateAppointmentStatusDto { Status = newStatus }));

        var saved = await _context.Appointments.AsNoTracking().SingleAsync(a => a.Id == appointment.Id);
        Assert.Equal(currentStatus, saved.AppointmentStatus); // nothing changed
    }
}