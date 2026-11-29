
using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs.Appointments;
//how the shape of the request should be
public class CreateAppointmentDto
{
    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    [Range(1, int.MaxValue)]
    public int PatientId { get; set; }

    [Required]
    public DateTimeOffset StartTime { get; set; }
}

public class UpdateAppointmentStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

public class AppointmentResponseDto
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string MRN { get; set; } = string.Empty;

    public DateTimeOffset StartTime { get; set; }

    public string Status { get; set; } = string.Empty;
}

public class PagedAppointmentResponseDto
{
    public List<AppointmentResponseDto> Items { get; set; } = new();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}
