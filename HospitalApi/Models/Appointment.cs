namespace HospitalApi.Models
{
    public class Appointment : BaseEntity
    {
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!; 

        public int PatientId { get; set; } 
        public Patient Patient { get; set; } = null!;
        public DateTimeOffset StartTime { get; set; }

        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Booked;

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}
