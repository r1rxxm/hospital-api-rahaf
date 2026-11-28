using HospitalApi.Data;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HospitalApi.Tests;

// A department with doctors, and a doctor with upcoming appointments, cannot be deleted (409).
public class DeleteRuleTests : IDisposable
{
    private readonly HospitalDbContext _context = TestDb.Create();

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task DeleteDepartment_WithActiveDoctors_ThrowsConflict()
    {
        var department = TestData.AddDepartment(_context);
        TestData.AddDoctor(_context, department);
        var service = new DepartmentService(_context);

        await Assert.ThrowsAsync<ConflictException>(() => service.DeleteAsync(department.Id));
        //^capture the conflict exception that happens here 
        //focusing more on checking that the row is still visible in the table because the delete should not have happened due to the conflict

        Assert.True(await _context.Departments.AnyAsync(d => d.Id == department.Id));
    }

    [Fact]
    public async Task DeleteDepartment_WithoutDoctors_SoftDeletesIt()
    {
        var department = TestData.AddDepartment(_context);
        var service = new DepartmentService(_context);

        var deleted = await service.DeleteAsync(department.Id);

        Assert.True(deleted);
        // hidden from normal queries by the global query filter...
        Assert.False(await _context.Departments.AnyAsync(d => d.Id == department.Id));
        // ...but the row is still in the table, flagged IsDeleted.
        Assert.True(await _context.Departments.IgnoreQueryFilters()
            .AnyAsync(d => d.Id == department.Id && d.IsDeleted));
    }

    [Fact]
    public async Task DeleteDoctor_WithUpcomingBookedAppointment_ThrowsConflict()
    {
        var doctor = TestData.AddDoctor(_context);
        var patient = TestData.AddPatient(_context);
        TestData.AddAppointment(_context, doctor, patient, TestTimes.NextWorkingDay(9));
        var service = new DoctorService(_context);

        await Assert.ThrowsAsync<ConflictException>(() => service.DeleteAsync(doctor.Id));
    }

    [Fact]
    public async Task DeleteDoctor_WhoseOnlyUpcomingAppointmentIsCancelled_IsDeleted()
    {
        var doctor = TestData.AddDoctor(_context);
        var patient = TestData.AddPatient(_context);
        TestData.AddAppointment(_context, doctor, patient,
            TestTimes.NextWorkingDay(9), AppointmentStatus.Cancelled);
        var service = new DoctorService(_context);

        var deleted = await service.DeleteAsync(doctor.Id);

        Assert.True(deleted);
    }
}