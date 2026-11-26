using HospitalApi.Data;
using HospitalApi.DTOs.Reports;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services;

public class ReportService : IReportService
{
    private readonly HospitalDbContext _context;

    public ReportService(HospitalDbContext context)
    {
        _context = context;
    }


    public async Task<DailySummaryDto> GetDailySummaryAsync(
        DateOnly date)
    {
        // The requested day's boundaries on the clinic's clock.
        var (dayStart, dayEnd) = ClinicTime.DayRange(date);

        // Retrieve appointments belonging to the requested date.
        var appointments = await _context.Appointments
            .Where(a => a.StartTime >= dayStart &&
                        a.StartTime < dayEnd)
            .Select(a => new
            {
                DepartmentName = a.Doctor.Department.Name,
                Status = a.AppointmentStatus
            })
            .ToListAsync();

        var departmentSummaries = appointments
            .GroupBy(a => a.DepartmentName)
            .Select(group => new DepartmentAppointmentSummaryDto
            {
                DepartmentName = group.Key,

                StatusCounts = group
                    .GroupBy(a => a.Status)
                    .Select(statusGroup => new StatusCountDto
                    {
                        Status = statusGroup.Key.ToString(),
                        Count = statusGroup.Count()
                    })
                    .ToList()
            })
            .ToList();

        return new DailySummaryDto
        {
            Date = date,
            TotalAppointments = appointments.Count,
            Departments = departmentSummaries
        };
    }
}