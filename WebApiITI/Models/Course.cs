using System.ComponentModel.DataAnnotations;

namespace WebApiITI.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Range(1, 10)]
        public int Credits { get; set; }

        // Navigation
        public ICollection<StudentCourse> StudentCourses { get; set; }

        public ICollection<CourseInstructor> CourseInstructors { get; set; }

    }
}