using HospitalApi.Data;
using HospitalApi.DTOs.Patients;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services;

public class PatientService : IPatientService
{
    private readonly HospitalDbContext _context;

    public PatientService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<PagedPatientResponseDto> GetAllAsync(
        string? search,
        int page,
        int pageSize)
    {
        var query = _context.Patients.AsQueryable();

        // Search by patient name or MRN.
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.FullName.Contains(search) ||
                p.MRN.Contains(search));
        }

        var totalCount = await query.CountAsync();

        var patients = await query
            .OrderBy(p => p.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatientResponseDto
            {
                Id = p.Id,
                MRN = p.MRN,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Phone = p.Phone
            })
            .ToListAsync();

        return new PagedPatientResponseDto
        {
            Items = patients,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)pageSize)
        };
    }

    public async Task<PatientResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Patients
            .Where(p => p.Id == id)
            .Select(p => new PatientResponseDto
            {
                Id = p.Id,
                MRN = p.MRN,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Phone = p.Phone
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PatientResponseDto> CreateAsync(
        CreatePatientDto dto)
    {
        var mrnExists = await _context.Patients
            .AnyAsync(p => p.MRN == dto.MRN);

        if (mrnExists)
        {
            throw new ConflictException(
                "A patient with this MRN already exists.");
        }

        var patient = new Patient
        {
            MRN = dto.MRN,
            FullName = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Phone = dto.Phone
        };

        _context.Patients.Add(patient);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(patient.Id))!;
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdatePatientDto dto)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient is null)
            return false;

        var mrnExists = await _context.Patients
            .AnyAsync(p => p.MRN == dto.MRN && p.Id != id);

        if (mrnExists)
        {
            throw new ConflictException(
                "Another patient already uses this MRN.");
        }

        patient.MRN = dto.MRN;
        patient.FullName = dto.FullName;
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Phone = dto.Phone;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient is null)
            return false;

        patient.IsDeleted = true;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<PatientAppointmentHistoryDto>>
        GetAppointmentHistoryAsync(int patientId)
    {
        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == patientId);

        if (!patientExists)
            throw new KeyNotFoundException("Patient not found.");

        return await _context.Appointments
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.StartTime)
            .Select(a => new PatientAppointmentHistoryDto
            {
                AppointmentId = a.Id,
                StartTime = a.StartTime,
                Status = a.AppointmentStatus.ToString(),
                DoctorName = a.Doctor.FullName,
                Specialty = a.Doctor.Speciality,
                DepartmentName = a.Doctor.Department.Name
            })
            .ToListAsync();
    }
}