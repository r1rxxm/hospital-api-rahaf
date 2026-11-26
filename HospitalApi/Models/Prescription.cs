using System.ComponentModel.DataAnnotations;

namespace HospitalApi.Models
{
    public class Prescription : BaseEntity
    {
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string MedicationName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Dosage { get; set; } = string.Empty;
    }
}
