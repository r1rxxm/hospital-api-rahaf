using System.ComponentModel.DataAnnotations;

namespace HospitalApi.Models
{
    public class Doctor : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Speciality { get; set; } = string.Empty;
        public int DepartmentId { get; set; } //foreign key to the department table

        public Department? Department { get; set; } //navigation property to the department table

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}

