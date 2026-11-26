//main class for the other entities to inherit base properties from, such as Id, CreatedAt, UpdatedAt, etc.

//abstract class that cant be instantiated on its own but inherited by other properties
namespace HospitalApi.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
