using System.ComponentModel.DataAnnotations;
using HospitalApi.DTOs;
using HospitalApi.Services;
using HospitalApi.Services.Interfaces;
using HospitalApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static HospitalApi.DTOs.DoctorDtos;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/doctors")]
    public class DoctorController : ControllerBase
    {
        //here we just call the methods created from service layer and return result
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService _doctorService)
        {
            this._doctorService = _doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? departmentId, string? specialty, [FromQuery] PagingQuery paging)
        {
            var doctors = await _doctorService.GetAllAsync(departmentId, specialty, paging.Page, paging.PageSize);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            if (doctor is null)
                return NotFound();
            return Ok(doctor);
        }

        [Authorize(Roles = Roles.Admin)]

        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorDto dto)
        {
            var doctor = await _doctorService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
        int id,
        UpdateDoctorDto dto)
        {
            var updated = await _doctorService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _doctorService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id:int}/slots")]
        public async Task<IActionResult> GetAvailableSlots(
            int id,
            [FromQuery, Required] DateOnly? date)
        {
            // [Required] makes a missing/invalid ?date= return 400 + ProblemDetails
            // instead of silently becoming 0001-01-01.
            var slots = await _doctorService.GetAvailableSlotsAsync(id, date!.Value);

            return Ok(slots);
        }
    }
}