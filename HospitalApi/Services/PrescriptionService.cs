using System.Linq.Expressions;
using HospitalApi.Data;
using HospitalApi.DTOs.Prescriptions;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly HospitalDbContext _context;

    public PrescriptionService(HospitalDbContext context)
    {
        _context = context;
    }

    // One mappin to be reused by every query that returns PrescriptionResponseDto
    private static readonly Expression<Func<Prescription, PrescriptionResponseDto>>
        ToResponse = p => new PrescriptionResponseDto
        {
            Id = p.Id,
            AppointmentId = p.AppointmentId,
            MedicationName = p.MedicationName,
            Dosage = p.Dosage,
            CreatedAt = p.CreatedAt
        };

    public async Task<List<PrescriptionResponseDto>> GetByAppointmentAsync(
        int appointmentId)
    {
        var appointmentExists = await _context.Appointments
            .AnyAsync(a => a.Id == appointmentId);

        if (!appointmentExists)
            throw new KeyNotFoundException("Appointment not found.");

        return await _context.Prescriptions
            .Where(p => p.AppointmentId == appointmentId)
            .OrderBy(p => p.Id)
            .Select(ToResponse)
            .ToListAsync();
    }

    public async Task<List<PatientPrescriptionDto>> GetByPatientAsync(
        int patientId)
    {
        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == patientId);

        if (!patientExists)
            throw new KeyNotFoundException("Patient not found.");

        return await _context.Prescriptions
            .Where(p => p.Appointment.PatientId == patientId)
            .OrderByDescending(p => p.Appointment.StartTime)
            .ThenBy(p => p.Id)
            .Select(p => new PatientPrescriptionDto
            {
                PrescriptionId = p.Id,
                AppointmentId = p.AppointmentId,
                AppointmentTime = p.Appointment.StartTime,
                DoctorName = p.Appointment.Doctor.FullName,
                MedicationName = p.MedicationName,
                Dosage = p.Dosage
            })
            .ToListAsync();
    }

    public async Task<PrescriptionResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Prescriptions
            .Where(p => p.Id == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync();
    }

    public async Task<PrescriptionResponseDto> CreateAsync(
        int appointmentId,
        CreatePrescriptionDto dto)
    {
        var appointment = await _context.Appointments
            .Where(a => a.Id == appointmentId)
            .Select(a => new { a.AppointmentStatus })
            .FirstOrDefaultAsync();

        if (appointment is null)
            throw new KeyNotFoundException("Appointment not found.");

        // prescription is written during or after the visit, never for a booking that has not started/never happened
        if (appointment.AppointmentStatus != AppointmentStatus.CheckedIn &&
            appointment.AppointmentStatus != AppointmentStatus.Completed)
        {
            throw new ConflictException(
                "Prescriptions can only be added to appointments that are checked in or completed.");
        }

        var prescription = new Prescription
        {
            AppointmentId = appointmentId,
            MedicationName = dto.MedicationName,
            Dosage = dto.Dosage
        };

        _context.Prescriptions.Add(prescription);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(prescription.Id))!;
    }

    public async Task<bool> UpdateAsync(int id, UpdatePrescriptionDto dto)
    {
        var prescription = await _context.Prescriptions
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prescription is null)
            return false;

        prescription.MedicationName = dto.MedicationName;
        prescription.Dosage = dto.Dosage;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var prescription = await _context.Prescriptions
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prescription is null)
            return false;

        prescription.IsDeleted = true;

        await _context.SaveChangesAsync();

        return true;
    }
}