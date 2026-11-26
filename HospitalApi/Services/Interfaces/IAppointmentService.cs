
using HospitalApi.DTOs.Appointments;

namespace HospitalApi.Services.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAsync(
        CreateAppointmentDto dto);

    Task<PagedAppointmentResponseDto> GetAllAsync(
        int? doctorId,
        int? patientId,
        DateOnly? date,
        int page,
        int pageSize);

    Task<AppointmentResponseDto?> GetByIdAsync(int id);

    Task<bool> UpdateStatusAsync(
        int id,
        UpdateAppointmentStatusDto dto);
}
