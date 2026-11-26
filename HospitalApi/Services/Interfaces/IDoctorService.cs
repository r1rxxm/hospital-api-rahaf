using HospitalApi.DTOs;

namespace HospitalApi.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<DoctorDtos.PagedDoctorResponseDto> GetAllAsync(
            int? departmentId,
            string? specialty,
            int page,
            int pageSize
            );

        Task<DoctorDtos.DoctorResponseDto?> GetByIdAsync(int id);
        Task<DoctorDtos.DoctorResponseDto> CreateAsync(
            DoctorDtos.CreateDoctorDto dto);
        Task<bool> UpdateAsync(
            int id,
            DoctorDtos.UpdateDoctorDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<DoctorDtos.DoctorSlotDto>> GetAvailableSlotsAsync(
            int id,
            DateOnly date);
    }
}
