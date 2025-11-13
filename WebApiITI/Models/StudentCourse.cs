using System.ComponentModel.DataAnnotations;

namespace WebApiITI.Models
{
    public class StudentCourse
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Range(0, 100)]
        public double Grade { get; set; }

    }
}