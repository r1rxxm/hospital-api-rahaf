using System.ComponentModel.DataAnnotations;

namespace HospitalApi.Models
{
    public class Patient : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string MRN { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public DateOnly DateOfBirth { get; set; }

        [MaxLength(15)]
        public string? Phone {  get; set; } = string.Empty;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
