using System.ComponentModel.DataAnnotations;

namespace WebApiITI.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(250)]
        public string Description { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string ManagerName { get; set; }
        public ICollection<Student>? Students { get; set; }
        public ICollection<Instructor>? Instructors { get; set; }



    }
}
