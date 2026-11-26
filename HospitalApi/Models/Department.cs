
using System.ComponentModel.DataAnnotations;

namespace HospitalApi.Models
{
    public class Department : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(150)]
        public string Location { get; set; }

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        //telling ef core that a department can have many doctors, and a doctor can belong to one department
        //how? Well, by instantiating one instance of Department class, and then adding the possibility of multiple doctors to that department (by creating a list),
        //we say that one instant of department class can have/store many doctors if needed.

    }
}
