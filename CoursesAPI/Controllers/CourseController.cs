using CoursesAPI.Data;
using CoursesAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // 1. get()
        [HttpGet]
        public async Task<IActionResult> get()
        {
            var courses = await _context.Courses.ToListAsync();
            if (courses == null || courses.Count == 0)
            {
                return NotFound(); // 404
            }
            return Ok(courses); // 200 + List<course>
        }

        // 2. getById(id)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> getById(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound(); // 404
            }
            return Ok(course); // 200 + course
        }

        // 3. couseByName(name) - مكتوبة بنفس الـ Spelling المطلوب في ملف التاسك
        [HttpGet("{name:alpha}")]
        public async Task<IActionResult> couseByName(string name)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Crs_name == name);
            if (course == null)
            {
                return NotFound(); // 404
            }
            return Ok(course); // 200 + course
        }

        // 4. post(course)
        [HttpPost]
        public async Task<IActionResult> post([FromBody] Course? course)
        {
            if (course == null)
            {
                return BadRequest(); // 400
            }

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(getById), new { id = course.ID }, course); // 201
        }

        // 5. put(id, course)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> put(int id, [FromBody] Course course)
        {
            if (id != course.ID)
            {
                return BadRequest(); // 400
            }

            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound(); // 404
            }

            existingCourse.Crs_name = course.Crs_name;
            existingCourse.crs_desc = course.crs_desc;
            existingCourse.Duration = course.Duration;

            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        // 6. deleteCourse(id)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> deleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound(); // 404
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            var remainingCourses = await _context.Courses.ToListAsync();
            return Ok(remainingCourses); // 200 + List<course>
        }
    }
}