using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfos1.Data;
using StudentInfos1.Model;

namespace StudentInfos1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public CoursesController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> Get()
        {
            var courses = await _dbContext.Courses.ToListAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetByGuid(Guid id)
        {
            var course = await _dbContext.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult<Course>> Post(Course course)
        {
            course.CourseId = Guid.NewGuid();
            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByGuid), new { id = course.CourseId }, course);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Course course)
        {
            var existingCourse = await _dbContext.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.Code = course.Code;
            existingCourse.Title = course.Title;
            existingCourse.Units = course.Units;
            await _dbContext.SaveChangesAsync();
            return Ok(existingCourse);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var course = await _dbContext.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            _dbContext.Courses.Remove(course);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
