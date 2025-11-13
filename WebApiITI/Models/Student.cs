using System.ComponentModel.DataAnnotations;

namespace WebApiITI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string? Name { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        public DateTime? EnrollmentDate { get; set; }

        // Navigation
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public ICollection<StudentCourse>? StudentCourses { get; set; }


    }
}
