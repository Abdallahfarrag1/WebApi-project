using System.ComponentModel.DataAnnotations;

namespace WebApiITI.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        [MaxLength(50)]
        public string Position { get; set; }
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public ICollection<CourseInstructor>? CourseInstructors { get; set; }

    }
}
