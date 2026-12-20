using Microsoft.AspNetCore.Mvc;
using FlashaApiDemo;
using Courseservice;
using CourseInterface;
namespace MyApi.controller
{
    [Route("api/courses")]
        [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_courseService.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetCourse(int id)
    {
        var course = _courseService.GetCourse(id);

        if (course == null)
            return NotFound();

        return Ok(course);
    }
     [HttpPost]
    public IActionResult AddCourse([FromBody]Course course)
    {
        if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _courseService.AddCourse(course);

            return CreatedAtAction(
                nameof(GetCourse),
                new { id = course.Id },
                course
            );
    }
     
   

    }
}