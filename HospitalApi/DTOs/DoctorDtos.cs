using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs
{
    public class DoctorDtos
    {
        public class CreateDoctorDto
        {
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string FullName { get; set; } = string.Empty;
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string Specialty { get; set; } = string.Empty;
            [Required]
            public int DepartmentId { get; set; }
        }

        public class UpdateDoctorDto
        {
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string FullName { get; set; } = string.Empty;
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string Specialty { get; set; } = string.Empty;
            [Required]
            public int DepartmentId { get; set; }
        }

        public class DoctorResponseDto
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Specialty { get; set; } = string.Empty;
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; } = string.Empty;
        }

        public class DoctorSlotDto
        {
            public string Time { get; set; } = string.Empty;
            public bool IsAvailable { get; set; }
        }

        public class PagedDoctorResponseDto
        {
            public List<DoctorResponseDto> Items { get; set; } = new();
            //creating a list containing items of type 'doctors' [list containing retrieved doctors in a format following the one above]
        
            public int Page { get; set; }

            public int PageSize { get; set; }
            public int TotalCount { get; set; }
            public int TotalPages { get; set; }
        }

    }
}
