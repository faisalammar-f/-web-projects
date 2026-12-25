using Microsoft.AspNetCore.Mvc;
using FlashaApiDemo;
using Courseservice;
using CourseInterface;
using FlashaApiDemo.Data;
namespace MyApi.controller
{
    [Route("api/courses")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly APIDbcontext _context;

        public CourseController(APIDbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Courses.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetCourse(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }
        [HttpPost]
        public IActionResult AddCourse([FromBody] Courses course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Courses.Add(course);
            _context.SaveChanges();
            return CreatedAtAction(
                nameof(GetCourse),
                new { id = course.CourseId },
                course
            );

        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateCourse(int id, [FromBody] Courses course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCourse = _context.Courses.Find(id);

            if (existingCourse == null)
            {
                return NotFound("Course not found");
            }

            if (id != course.CourseId)
            {
                return BadRequest("Course ID mismatch");
            }

            existingCourse.Coursename = course.Coursename;
            existingCourse.DurationHours = course.DurationHours;

            _context.Courses.Update(existingCourse);

            _context.SaveChanges();

            return Ok(existingCourse);
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteCourse(int id)
        {
            if (id == 0)
            {
                return BadRequest("the value of courseid must be positive integer ");
            }
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id);
            if (course == null)
            {
                return NotFound("Course not found");
            }
            _context.Courses.Remove(course);
            _context.SaveChanges();
            return Ok("deleted successfuly");



        }
    }
}