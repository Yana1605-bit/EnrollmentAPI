using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfos1.Data;
using StudentInfos1.Model;

namespace StudentInfos1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorsController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public InstructorsController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Instructor>>> Get()
        {
            var instructors = await _dbContext.Instructors.ToListAsync();
            return Ok(instructors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Instructor>> GetByGuid(Guid id)
        {
            var instructor = await _dbContext.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return Ok(instructor);
        }

        [HttpPost]
        public async Task<ActionResult<Instructor>> Post(Instructor instructor)
        {
            if (string.IsNullOrWhiteSpace(instructor.EmployeeNo))
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(instructor.FirstName) || string.IsNullOrWhiteSpace(instructor.LastName))
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(instructor.Email))
            {
                return NotFound();
            }

            instructor.InstructorId = Guid.NewGuid();

            _dbContext.Instructors.Add(instructor);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByGuid), new { id = instructor.InstructorId }, instructor);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, Instructor instructor)
        {
            var existingInstructor = await _dbContext.Instructors.FindAsync(id);
            if (existingInstructor == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(instructor.EmployeeNo))
            {
                return NotFound();
            }

            existingInstructor.EmployeeNo = instructor.EmployeeNo;
            existingInstructor.FirstName = instructor.FirstName;
            existingInstructor.LastName = instructor.LastName;
            existingInstructor.Email = instructor.Email;
            existingInstructor.DepartmentId = instructor.DepartmentId;

            await _dbContext.SaveChangesAsync();
            return Ok(existingInstructor);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var instructor = await _dbContext.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }

            _dbContext.Instructors.Remove(instructor);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
