using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiITI.Models;
using WebApiITI.Repo;

namespace WebApiITI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepository<Department> _dept;

        public DepartmentController(IGenericRepository<Department> dept)
        {
            _dept = dept;
        }
        
        
 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetAll()
        {
            var departments = await _dept.GetAllAsync();
            return Ok(departments);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetById(int id)
        {
            var department = await _dept.GetByIdAsync(id);
            if (department == null)
                return NotFound();

            return Ok(department);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Create(Department department)
        {
            await _dept.AddAsync(department);
            return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
           

        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Department department)
        {
            if (id != department.Id)
                return BadRequest("ID mismatch between route and body.");

            var existing = await _dept.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Department with ID {id} not found.");

            existing.Name = department.Name;
            existing.Description = department.Description;
            existing.Address = department.Address;
            existing.ManagerName = department.ManagerName;

            await _dept.UpdateAsync(existing);
            return Ok(existing);


        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _dept.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _dept.DeleteAsync(id);
            return NoContent();
        }

    }
}














