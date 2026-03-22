using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfos1.Data;
using StudentInfos1.Model;

namespace StudentInfos1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public EnrollmentsController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> Get()
        {
            var enrollments = await _dbContext.Enrollments.ToListAsync();
            return Ok(enrollments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetByGuid(Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(enrollment);
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> Post(Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            enrollment.EnrollmentId = Guid.NewGuid();

            _dbContext.Enrollments.Add(enrollment);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByGuid), new { id = enrollment.EnrollmentId }, enrollment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var existingEnrollment = await _dbContext.Enrollments.FindAsync(id);
            if (existingEnrollment == null)
            {
                return NotFound();
            }

            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.Semester = enrollment.Semester;
            existingEnrollment.Grade = enrollment.Grade;

            await _dbContext.SaveChangesAsync();

            return Ok(existingEnrollment);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }

            _dbContext.Enrollments.Remove(enrollment);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<Enrollment>>> GetByStudentId(Guid studentId)
        {
            var enrollments = await _dbContext.Enrollments
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

            return Ok(enrollments);
        }
    }
}
