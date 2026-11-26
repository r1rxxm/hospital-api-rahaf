using HospitalApi.DTOs;
using static HospitalApi.DTOs.DepartmentDtos;

namespace HospitalApi.Services.Interfaces
{
    public interface IDepartmentService
    {
        
        Task<List<DepartmentDtos.DepartmentResponseDto>> GetAllAsync();

        Task<DepartmentDtos.DepartmentResponseDto?> GetByIdAsync(int id);

        Task<DepartmentDtos.DepartmentResponseDto> CreateAsync(
            DepartmentDtos.CreateDepartmentDto dto);

        Task<bool> UpdateAsync(
            int id,
            DepartmentDtos.UpdateDepartmentsDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
