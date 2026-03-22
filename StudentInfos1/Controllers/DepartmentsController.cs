using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfos1.Data;
using StudentInfos1.Model;

namespace StudentInfos1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public DepartmentsController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> Get()
        {
            var departments = await _dbContext.Departments.ToListAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetByGuid(Guid id)
        {
            var department = await _dbContext.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }

        [HttpPost]
        public async Task<ActionResult<Department>> Post(Department department)
        {
            department.DepartmentId = Guid.NewGuid();
            _dbContext.Departments.Add(department);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByGuid), new { id = department.DepartmentId }, department);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Department department)
        {
            var existingDepartment = await _dbContext.Departments.FindAsync(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }
            existingDepartment.Code = department.Code;
            existingDepartment.Name = department.Name;
            existingDepartment.Office = department.Office;
            await _dbContext.SaveChangesAsync();
            return Ok(existingDepartment);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var existingDepartment = await _dbContext.Departments.FindAsync(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }
            _dbContext.Departments.Remove(existingDepartment);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
