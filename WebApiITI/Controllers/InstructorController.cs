using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiITI.Context;
using WebApiITI.DTO;
using WebApiITI.Models;
using WebApiITI.Repo;

namespace WebApiITI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
         private readonly IGenericRepository<Instructor> _inst;
        private readonly ITIContext _context;
        private readonly IMapper _mapper;

        public InstructorController(IGenericRepository<Instructor> inst,ITIContext context,IMapper mapper)
        {

            _inst = inst;
            _context = context;
            _mapper = mapper;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Instructor>>> GetAll()
        {
             var instructors = await _context.Instructors
                .Include(i => i.Department)
                .ToListAsync();

            var dtos = _mapper.Map<List<InstructorDto>>(instructors);
            return Ok(dtos);

        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<ActionResult<Instructor>> GetById(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound($"Instructor with ID {id} not found.");

            var dto = _mapper.Map<InstructorDto>(instructor);
            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<ActionResult> Create(Instructor instructor)
        {
            var deptExists = await _context.Departments.AnyAsync(d => d.Id == instructor.DepartmentId);
            if (!deptExists)
                return BadRequest($"Department with ID {instructor.DepartmentId} does not exist.");

            await _inst.AddAsync(instructor);
            return CreatedAtAction(nameof(GetById), new { id = instructor.Id }, instructor);

        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Update(int id, Instructor instructor)
        {
            if (id != instructor.Id)
                return BadRequest("ID mismatch between route and body.");

            var existing = await _inst.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Instructor with ID {id} not found.");
            existing.Name = instructor.Name;
            existing.Email = instructor.Email;
            existing.Salary = instructor.Salary;
            existing.Position = instructor.Position;
            existing.DepartmentId = instructor.DepartmentId;
            await _inst.UpdateAsync(existing);
            return Ok(existing);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _inst.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _inst.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Instructor>>> Filter([FromQuery] int? id,
                                                                        [FromQuery] string? name,
                                                                        [FromQuery] string? email)
        {
            var query = _context.Instructors.AsQueryable();

            if (id.HasValue)
                query = query.Where(i => i.Id == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(i => i.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(i => i.Email.Contains(email));

            var result = await query.ToListAsync();
            var dtos = _mapper.Map<List<InstructorDto>>(result);
            return Ok(dtos);

        }

    }
}
















