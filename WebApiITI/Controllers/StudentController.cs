using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiITI.Context;
using WebApiITI.DTO;
using WebApiITI.Models;

namespace WebApiITI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly ITIContext _context;
        private readonly IMapper _mapper;

        public StudentController(ITIContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet("{id}")]
        
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            var dto = _mapper.Map<StudentDto>(student);
            return Ok(dto);
        }

        [HttpGet]
 
       
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetAllStudents()
        {
            var students = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .ToListAsync();

            var dtos = _mapper.Map<List<StudentDto>>(students);
            return Ok(dtos);
        }

        [HttpPost]
        [Authorize(Roles = "Student,Admin")]
        public async Task<ActionResult> CreateStudent(Student student)
        {
            _context.Students.Add(student);
            var deptExists = await _context.Departments.AnyAsync(d => d.Id == student.DepartmentId);
            if (!deptExists)
                return BadRequest($"Department with ID {student.DepartmentId} does not exist.");

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> UpdateStudent(int id, Student updatedStudent)
        {
            if (id != updatedStudent.Id)
                return BadRequest();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            student.EnrollmentDate = updatedStudent.EnrollmentDate;
            student.DepartmentId = updatedStudent.DepartmentId;

            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }


    }
}
