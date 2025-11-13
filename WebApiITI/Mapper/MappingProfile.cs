using AutoMapper;
using WebApiITI.DTO;
using WebApiITI.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>()
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(dest => dest.Courses, opt => opt.MapFrom(src =>
                src.StudentCourses.Select(sc => new CourseGradeDto
                {
                    CourseTitle = sc.Course.Title,
                    Grade = sc.Grade
                }).ToList()));

        CreateMap<Instructor, InstructorDto>()
           .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));

    }
}