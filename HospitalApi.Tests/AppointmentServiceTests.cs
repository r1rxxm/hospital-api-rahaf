using HospitalApi.DTOs.Appointments;
using HospitalApi.Data;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HospitalApi.Tests;

public class AppointmentServiceTests : IDisposable
{
    private readonly HospitalDbContext _context = TestDb.Create();
    private readonly AppointmentService _service;
    private readonly Doctor _doctor;
    private readonly Patient _patient;

    public AppointmentServiceTests()
    {
        _service = new AppointmentService(_context);
        _doctor = TestData.AddDoctor(_context);
        _patient = TestData.AddPatient(_context);
    }

    public void Dispose() => _context.Dispose();

    private CreateAppointmentDto Dto(DateTimeOffset start, int? patientId = null) => new()
    {
        DoctorId = _doctor.Id,
        PatientId = patientId ?? _patient.Id,
        StartTime = start
    };

    //booking is valid only if the slot is valid:

    [Fact]
    public async Task CreateAsync_ValidSlot_BooksTheAppointment()
    {
        //arrange, act, assert (AAA) sequence when testing:

        var slot = TestTimes.NextWorkingDay(9);
        var result = await _service.CreateAsync(Dto(slot));

        Assert.Equal("Booked", result.Status);
        Assert.Equal(_doctor.Id, result.DoctorId);
        Assert.Equal(1, await _context.Appointments.CountAsync());
        //we tested: if the appointment status was what we expected aka Booked, if the doctor is the one we expected, and if appointments table actually has the appointment we just created

    }

    [Theory]
    [InlineData(8, 0)]   // first slot of the day
    [InlineData(15, 30)] // last slot of the day ends exactly at 16:00
    public async Task CreateAsync_FirstAndLastSlotOfTheDay_AreAccepted(int hour, int minute)
    {
        var result = await _service.CreateAsync(Dto(TestTimes.NextWorkingDay(hour, minute)));

        Assert.Equal("Booked", result.Status);
    }

    // rule: booking cannot be in the past

    [Fact]
    public async Task CreateAsync_InThePast_ThrowsArgumentException()
    {
        var past = DateTimeOffset.UtcNow.AddHours(-2);

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(Dto(past)));

        Assert.Contains("future", ex.Message);
    }

    // Sunday to Thursday only -- no weekends

    [Theory]
    [InlineData(DayOfWeek.Friday)]
    [InlineData(DayOfWeek.Saturday)]
    public async Task CreateAsync_OnTheWeekend_ThrowsArgumentException(DayOfWeek day)
    {
        var weekendSlot = TestTimes.Next(day, 9);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(Dto(weekendSlot)));
    }

    // booking cant be outside of 08:00 to 16:00 (working hours)

    [Theory]
    [InlineData(7, 30)]  
    [InlineData(16, 0)]  
    [InlineData(23, 30)] // late night which used to slip through because 00:00 wraps around
    public async Task CreateAsync_OutsideWorkingHours_ThrowsArgumentException(int hour, int minute)
    {
        var slot = TestTimes.NextWorkingDay(hour, minute);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(Dto(slot)));
    }

    // booking only in 30 mins slot:

    [Theory]
    [InlineData(9, 10)]
    [InlineData(9, 45)]
    public async Task CreateAsync_NotOnA30MinuteBoundary_ThrowsArgumentException(int hour, int minute)
    {
        var slot = TestTimes.NextWorkingDay(hour, minute);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(Dto(slot)));
    }

    // no double booking 

    [Fact]
    public async Task CreateAsync_SameDoctorSameTime_ThrowsConflict()
    {
        var slot = TestTimes.NextWorkingDay(10);
        await _service.CreateAsync(Dto(slot));

        var anotherPatient = TestData.AddPatient(_context, "MRN-002");

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(Dto(slot, anotherPatient.Id)));
    }

    [Fact]
    public async Task CreateAsync_SlotOfACancelledAppointment_CanBeBookedAgain()
    {
        var slot = TestTimes.NextWorkingDay(11);
        var first = await _service.CreateAsync(Dto(slot));
        await _service.UpdateStatusAsync(first.Id, new UpdateAppointmentStatusDto { Status = "Cancelled" });

        var second = await _service.CreateAsync(Dto(slot));

        Assert.Equal("Booked", second.Status);
    }
}