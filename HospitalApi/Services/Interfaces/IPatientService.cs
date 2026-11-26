using HospitalApi.DTOs.Patients;

namespace HospitalApi.Services.Interfaces;

public interface IPatientService
{
    Task<PagedPatientResponseDto> GetAllAsync(
        string? search,
        int page,
        int pageSize);

    Task<PatientResponseDto?> GetByIdAsync(int id);

    Task<PatientResponseDto> CreateAsync(CreatePatientDto dto);

    Task<bool> UpdateAsync(int id, UpdatePatientDto dto);

    Task<bool> DeleteAsync(int id);

    Task<List<PatientAppointmentHistoryDto>> GetAppointmentHistoryAsync(
        int patientId);
}