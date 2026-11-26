using HospitalApi.DTOs;
using HospitalApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static HospitalApi.DTOs.DepartmentDtos;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Route("api/departments")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        //GET, POST, PUT, DELETE all for Department now

        [HttpGet] //get all
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentService.GetAllAsync();
            return Ok(departments);
        }

        [HttpGet("{id:int}")] //get by id
        public async Task<IActionResult> GetById(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);
            if (department is null)
                return NotFound();
            return Ok(department);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentDto dto)
        {
            var department = await _departmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = department.Id },
                department);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
        int id, DepartmentDtos.UpdateDepartmentsDto dto)
        {
            var updated = await _departmentService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _departmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
