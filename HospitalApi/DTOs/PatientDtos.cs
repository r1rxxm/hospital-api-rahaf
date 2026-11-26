using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs.Patients;

public class CreatePatientDto
{
    [Required]
    [StringLength(100)]
    public string MRN { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    [Phone]
    [StringLength(15)]
    public string? Phone { get; set; }
}

public class UpdatePatientDto
{
    [Required]
    [StringLength(100)]
    public string MRN { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    [Phone]
    [StringLength(15)]
    public string? Phone { get; set; }
}

public class PatientResponseDto
{
    public int Id { get; set; }

    public string MRN { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string? Phone { get; set; }
}

public class PagedPatientResponseDto
{
    public List<PatientResponseDto> Items { get; set; } = new();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}

public class PatientAppointmentHistoryDto
{
    public int AppointmentId { get; set; }

    public DateTimeOffset StartTime { get; set; }

    public string Status { get; set; } = string.Empty;

    public string DoctorName { get; set; } = string.Empty;

    public string Specialty { get; set; } = string.Empty;

    public string DepartmentName { get; set; } = string.Empty;
}