using System.Data;
using HospitalApi.Data;
using HospitalApi.DTOs.Appointments;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services;

public class AppointmentService : IAppointmentService
{
    private readonly HospitalDbContext _context;

    public AppointmentService(HospitalDbContext context)
    {
        _context = context;
    }
    //multiple steps to be checked when booking an appointment, such as:
    public async Task<AppointmentResponseDto> CreateAsync(
        CreateAppointmentDto dto)
    {
        // 1. Check that doctor exists.
        var doctorExists = await _context.Doctors
            .AnyAsync(d => d.Id == dto.DoctorId);

        if (!doctorExists)
            throw new KeyNotFoundException("Doctor not found.");

        // 2. Check that patient exists.
        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == dto.PatientId);

        if (!patientExists)
            throw new KeyNotFoundException("Patient not found.");

        // Convert to clinic time FIRST, so every rule below is checked on the
        // clinic's clock no matter which offset the client sent (+00:00, +05:30...).
        // The appointment is also stored with the +03:00 offset.
        var start = ClinicTime.ToClinic(dto.StartTime);
        var end = start.Add(ClinicTime.SlotLength);

        // 3. appointment date & time not set in the past
        if (start <= DateTimeOffset.UtcNow)
        {
            throw new ArgumentException(
                "Appointments must be booked in the future.");
        }

        // 4. Working days: Sunday through Thursday.
        if (!ClinicTime.IsWorkingDay(start.DayOfWeek))
        {
            throw new ArgumentException(
                "Appointments are only available Sunday through Thursday.");
        }

        // 5. Working hours: 08:00 to 16:00 (the whole 30 minutes must fit).
        if (start.TimeOfDay < ClinicTime.OpeningTime ||
            start.TimeOfDay + ClinicTime.SlotLength > ClinicTime.ClosingTime)
        {
            throw new ArgumentException(
                "Appointments must be between 08:00 and 16:00.");
        }

        // 6. Must start on a 30-minute boundary.
        if (start.TimeOfDay.Ticks % ClinicTime.SlotLength.Ticks != 0)
        {
            throw new ArgumentException(
                "Appointments must start on a 30-minute interval.");
        }

        // 7. Prevent overlapping bookings.
        // Serializable transaction helps protect the check-and-insert operation from concurrent booking requests.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var overlappingAppointment = await _context.Appointments
            .AnyAsync(a =>
                a.DoctorId == dto.DoctorId &&
                (a.AppointmentStatus == AppointmentStatus.Booked ||
                 a.AppointmentStatus == AppointmentStatus.CheckedIn) &&
                a.StartTime > start.Subtract(ClinicTime.SlotLength) &&
                a.StartTime < end);

        if (overlappingAppointment)
        {
            throw new ConflictException(
                "This doctor already has an appointment during that time.");
        }

        var appointment = new Appointment
        {
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            StartTime = start,
            AppointmentStatus = AppointmentStatus.Booked
        };

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return (await GetByIdAsync(appointment.Id))!;
    }

    public async Task<PagedAppointmentResponseDto> GetAllAsync(
        int? doctorId,
        int? patientId,
        DateOnly? date,
        int page,
        int pageSize)
    {
        var query = _context.Appointments.AsQueryable();

        if (doctorId.HasValue)
        {
            query = query.Where(a =>
                a.DoctorId == doctorId.Value);
        }

        if (patientId.HasValue)
        {
            query = query.Where(a =>
                a.PatientId == patientId.Value);
        }

        if (date.HasValue)
        {

            var (dayStart, dayEnd) = ClinicTime.DayRange(date.Value);

            query = query.Where(a =>
                a.StartTime >= dayStart &&
                a.StartTime < dayEnd);
        }

        var totalCount = await query.CountAsync();

        var appointments = await query
            .OrderBy(a => a.StartTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.FullName,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                MRN = a.Patient.MRN,
                StartTime = a.StartTime,
                Status = a.AppointmentStatus.ToString()
            })
            .ToListAsync();

        return new PagedAppointmentResponseDto
        {
            Items = appointments,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)pageSize)
        };
    }

    public async Task<AppointmentResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Where(a => a.Id == id)
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.FullName,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                MRN = a.Patient.MRN,
                StartTime = a.StartTime,
                Status = a.AppointmentStatus.ToString()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateStatusAsync(
        int id,
        UpdateAppointmentStatusDto dto)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
            return false;

        if (!Enum.TryParse<AppointmentStatus>(
            dto.Status,
            true,
            out var newStatus) ||
            !Enum.IsDefined(newStatus))
        {
            throw new ArgumentException(
                "Invalid appointment status.");
        }

        var currentStatus = appointment.AppointmentStatus;

        // Booked -> CheckedIn, Cancelled or NoShow
        // CheckedIn -> Completed
        var validTransition =
            (currentStatus == AppointmentStatus.Booked &&
             (newStatus == AppointmentStatus.CheckedIn ||
              newStatus == AppointmentStatus.Cancelled ||
              newStatus == AppointmentStatus.NoShow))
            ||
            (currentStatus == AppointmentStatus.CheckedIn &&
             newStatus == AppointmentStatus.Completed);

        if (!validTransition)
        {
            throw new ConflictException(
                $"Cannot change appointment status from {currentStatus} to {newStatus}.");
        }

        appointment.AppointmentStatus = newStatus;

        await _context.SaveChangesAsync();

        return true;
    }
}