using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfos1.Data;
using StudentInfos1.Model;

namespace StudentInfos1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public SectionsController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Section>>> Get()
        {
            var sections = await _dbContext.Sections.ToListAsync();
            return Ok(sections);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Section>> GetByGuid(Guid id)
        {
            var section = await _dbContext.Sections.FirstOrDefaultAsync(s => s.SectionId == id);

            if (section == null)
            {
                return NotFound();
            }
            return Ok(section);
        }

        [HttpPost]
        public async Task<ActionResult<Section>> Post(Section section)
        {
            if (string.IsNullOrWhiteSpace(section.SectionCode))
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(section.Room))
            {
                return NotFound();
            }

            section.SectionId = Guid.NewGuid();

            _dbContext.Sections.Add(section);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByGuid), new { id = section.SectionId }, section);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Section section)
        {
            var existingSection = await _dbContext.Sections.FindAsync(id);

            if (existingSection == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(section.SectionCode))
            {
                return NotFound();
            }

            existingSection.SectionCode = section.SectionCode;
            existingSection.CourseId = section.CourseId;
            existingSection.InstructorId = section.InstructorId;
            existingSection.Room = section.Room;
            existingSection.Schedule = section.Schedule;

            await _dbContext.SaveChangesAsync();

            return Ok(existingSection);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var section = await _dbContext.Sections.FindAsync(id);
            if (section == null)
            {
                return NotFound();
            }

            _dbContext.Sections.Remove(section);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
