using HospitalApi.Data;
using HospitalApi.DTOs;
using HospitalApi.Exceptions;
using HospitalApi.Models;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static HospitalApi.DTOs.DepartmentDtos;

namespace HospitalApi.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HospitalDbContext _context;

        public DepartmentService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentDtos.DepartmentResponseDto>> GetAllAsync()
        {
            //querying with LINQ
            return await _context.Departments
                .Select(d => new DepartmentResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Location = d.Location
                })
                .ToListAsync();
        }

        public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Where(d => d.Id == id)
                .Select(d => new DepartmentResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Location = d.Location
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DepartmentResponseDto> CreateAsync(
            CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                Location = dto.Location
            };

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                Location = department.Location
            };
        }

        public async Task<bool> UpdateAsync(
            int id, DepartmentDtos.UpdateDepartmentsDto dto)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department is null)
                return false;

            department.Name = dto.Name;
            department.Location = dto.Location;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);


            if (department is null)
                return false;

            // Doctors that are already soft-deleted are hidden by the query filter,
            // so this only counts doctors who are still active.
            var hasDoctors = await _context.Doctors
                .AnyAsync(d => d.DepartmentId == id);

            if (hasDoctors)
            {
                throw new ConflictException(
                    "Cannot delete a department that still has doctors. Move or delete the doctors first.");
            }

            department.IsDeleted = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}