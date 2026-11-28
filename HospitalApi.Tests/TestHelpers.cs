
using HospitalApi.Data;
using HospitalApi.Models;
using HospitalApi.Services;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Tests;

// this file Creates a brand-new empty, in-memory database for each test.
public static class TestDb
{
    public static HospitalDbContext Create()
    {
        var options = new DbContextOptionsBuilder<HospitalDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique name = tests never share data
            .Options;

        return new HospitalDbContext(options);
    }
}

//Small shortcuts to put ready-made rows in the test database ("Arrange" step)
public static class TestData
{
    public static Department AddDepartment(HospitalDbContext context)
    {
        var department = new Department { Name = "Cardiology", Location = "Building A" };
        context.Departments.Add(department);
        context.SaveChanges();
        return department;
    }

    public static Doctor AddDoctor(HospitalDbContext context, Department? department = null)
    {
        department ??= AddDepartment(context);

        var doctor = new Doctor
        {
            FullName = "Dr. Test",
            Speciality = "Cardiology",
            DepartmentId = department.Id
        };
        context.Doctors.Add(doctor);
        context.SaveChanges();
        return doctor;
    }

    public static Patient AddPatient(HospitalDbContext context, string mrn = "MRN-001")
    {
        var patient = new Patient
        {
            MRN = mrn,
            FullName = "Test Patient",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Phone = "0500000000"
        };
        context.Patients.Add(patient);
        context.SaveChanges();
        return patient;
    }

    public static Appointment AddAppointment(
        HospitalDbContext context,
        Doctor doctor,
        Patient patient,
        DateTimeOffset start,
        AppointmentStatus status = AppointmentStatus.Booked)
    {
        var appointment = new Appointment
        {
            DoctorId = doctor.Id,
            PatientId = patient.Id,
            StartTime = start,
            AppointmentStatus = status
        };
        context.Appointments.Add(appointment);
        context.SaveChanges();
        return appointment;
    }
}


// Builds dates that are ALWAYS valid no matter which day the tests run
// (a hard-coded date would eventually be "in the past" and break the tests).

public static class TestTimes
{
    public static DateTimeOffset At(DateOnly date, int hour, int minute = 0) =>
        new(date.ToDateTime(new TimeOnly(hour, minute)), ClinicTime.Offset);

    /// <summary>The next Sunday-Thursday after today, at the given clinic time.</summary>
    public static DateTimeOffset NextWorkingDay(int hour, int minute = 0)
    {
        var date = ClinicTime.Today.AddDays(1);

        while (!ClinicTime.IsWorkingDay(date))
            date = date.AddDays(1);

        return At(date, hour, minute);
    }

    /// <summary>The next given weekday (e.g. the next Friday) at the given clinic time.</summary>
    public static DateTimeOffset Next(DayOfWeek day, int hour, int minute = 0)
    {
        var date = ClinicTime.Today.AddDays(1);

        while (date.DayOfWeek != day)
            date = date.AddDays(1);

        return At(date, hour, minute);
    }
}