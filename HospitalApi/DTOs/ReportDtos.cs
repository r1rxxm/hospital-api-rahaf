namespace HospitalApi.DTOs.Reports;

public class DailySummaryDto
{
    public DateOnly Date { get; set; }

    public int TotalAppointments { get; set; }

    public List<DepartmentAppointmentSummaryDto> Departments
    { get; set; } = new();
}

public class DepartmentAppointmentSummaryDto
{
    public string DepartmentName { get; set; } = string.Empty;

    public List<StatusCountDto> StatusCounts { get; set; } = new();
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;

    public int Count { get; set; }
}