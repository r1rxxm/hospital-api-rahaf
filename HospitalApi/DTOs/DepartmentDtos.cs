using System.ComponentModel.DataAnnotations;

namespace HospitalApi.DTOs
{

    public class DepartmentDtos
    {
        public class CreateDepartmentDto
        {
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [StringLength(150, MinimumLength = 2)]
            public string Location { get; set; } = string.Empty;
        }
        public class UpdateDepartmentsDto
        {
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [StringLength(150, MinimumLength = 2)]
            public string Location { get; set; } = string.Empty;
        }
        public class DepartmentResponseDto
        {
            public int Id { get; set; }

            public string Name { get; set; } = string.Empty;

            public string Location { get; set; } = string.Empty;
        }

    }
}
