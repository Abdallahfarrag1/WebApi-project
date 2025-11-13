namespace WebApiITI.DTO
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string DepartmentName { get; set; }
        public List<CourseGradeDto> Courses { get; set; }
    }

    public class CourseGradeDto
    {
        public string CourseTitle { get; set; }
        public double Grade { get; set; }
    }

}
