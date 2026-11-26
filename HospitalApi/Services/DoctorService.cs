using HospitalApi.Data;
using HospitalApi.DTOs;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static HospitalApi.DTOs.DoctorDtos;

namespace HospitalApi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly HospitalDbContext _context;

        public DoctorService(HospitalDbContext context)
        {
            _context = context;
        }
        // GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync methodss

        public async Task<DoctorDtos.PagedDoctorResponseDto> GetAllAsync(int? departmentId, string? specialty, int page, int pageSize)
        {
            var query = _context.Doctors.Include(d => d.Department).AsQueryable();

            //filtering by departmesent:
            if (departmentId.HasValue)
                query = query.Where(d => d.DepartmentId == departmentId.Value);
            //by spcelaity
            if (!string.IsNullOrEmpty(specialty))
                query = query.Where(d => d.Speciality == specialty);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var doctors = await query.OrderBy(d => d.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DoctorDtos.DoctorResponseDto
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Specialty = d.Speciality,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department.Name
                })
                .ToListAsync();

            return new DoctorDtos.PagedDoctorResponseDto
            {
                Items = doctors,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }


        public async Task<DoctorDtos.DoctorResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Doctors
                .Where(d => d.Id == id)
                .Select(d => new DoctorDtos.DoctorResponseDto
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Specialty = d.Speciality,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department.Name
                })
                .FirstOrDefaultAsync();
        }
        public async Task<DoctorDtos.DoctorResponseDto> CreateAsync(DoctorDtos.CreateDoctorDto dto)
        {
            var department = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);

            if (!department)
                throw new ArgumentException("The selected Department does not exist");

            var doctor = new Doctor
            {
                FullName = dto.FullName,
                Speciality = dto.Specialty,
                DepartmentId = dto.DepartmentId
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(doctor.Id))!;
        }

        public async Task<bool> UpdateAsync(int id, DoctorDtos.UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return false;

            var department = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);

            if (!department)
                throw new ArgumentException("The selected Department does not exist");

            doctor.FullName = dto.FullName;
            doctor.Speciality = dto.Specialty;
            doctor.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return false;

            //deleting a doctor who still has ucpoming appointments orphans the patients who booked the appointments
            //so we can't remove any doctor with active upcoming appts
            var hasFutureAppointments = await _context.Appointments
                .AnyAsync(a =>
                    a.DoctorId == id &&
                    a.StartTime > DateTimeOffset.UtcNow &&
                    (a.AppointmentStatus == AppointmentStatus.Booked ||
                     a.AppointmentStatus == AppointmentStatus.CheckedIn));

            if (hasFutureAppointments)
            {
                throw new ConflictException(
                    "Cannot delete a doctor who still has upcoming appointments. Cancel or complete them first.");
            }

            doctor.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<DoctorSlotDto>> GetAvailableSlotsAsync(
            int id,
            DateOnly date)
        {
            var doctorExists = await _context.Doctors
                .AnyAsync(d => d.Id == id);

            if (!doctorExists)
                throw new KeyNotFoundException("Doctor not found.");
            if (!ClinicTime.IsWorkingDay(date))
                return new List<DoctorSlotDto>();

            var (dayStart, dayEnd) = ClinicTime.DayRange(date);

            // Fetch only appointments that block availability.
            var bookedTimes = await _context.Appointments
                .Where(a => a.DoctorId == id)
                .Where(a => a.StartTime >= dayStart && a.StartTime < dayEnd)
                .Where(a =>
                    a.AppointmentStatus == AppointmentStatus.Booked ||
                    a.AppointmentStatus == AppointmentStatus.CheckedIn)
                .Select(a => a.StartTime)
                .ToListAsync();

            // Compare on the CLINIC's clock, not on whatever offset was stored.
            var bookedTimeValues = bookedTimes
                .Select(a => ClinicTime.ToClinic(a).TimeOfDay)
                .ToHashSet();

            // 08:00 through 15:30, in 30-minute intervals.
            return ClinicTime.SlotTimes()
                .Select(time => new DoctorSlotDto
                {
                    Time = time.ToString(@"hh\:mm"),
                    IsAvailable = !bookedTimeValues.Contains(time)
                })
                .ToList();
        }
    }
}