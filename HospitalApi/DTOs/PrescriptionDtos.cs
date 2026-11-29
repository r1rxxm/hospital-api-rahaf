using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs.Prescriptions;

public class CreatePrescriptionDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string MedicationName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Dosage { get; set; } = string.Empty;
}

public class UpdatePrescriptionDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string MedicationName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Dosage { get; set; } = string.Empty;
}

public class PrescriptionResponseDto
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public string MedicationName { get; set; } = string.Empty;

    public string Dosage { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}

// One row of a patient's medication history
public class PatientPrescriptionDto
{
    public int PrescriptionId { get; set; }

    public int AppointmentId { get; set; }

    public DateTimeOffset AppointmentTime { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string MedicationName { get; set; } = string.Empty;

    public string Dosage { get; set; } = string.Empty;
}