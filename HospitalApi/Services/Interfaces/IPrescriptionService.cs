using HospitalApi.DTOs.Prescriptions;

namespace HospitalApi.Services.Interfaces;

public interface IPrescriptionService
{
    Task<List<PrescriptionResponseDto>> GetByAppointmentAsync(
        int appointmentId);

    Task<List<PatientPrescriptionDto>> GetByPatientAsync(int patientId);

    Task<PrescriptionResponseDto?> GetByIdAsync(int id);

    Task<PrescriptionResponseDto> CreateAsync(
        int appointmentId,
        CreatePrescriptionDto dto);

    Task<bool> UpdateAsync(int id, UpdatePrescriptionDto dto);

    Task<bool> DeleteAsync(int id);
}