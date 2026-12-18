using Microsoft.AspNetCore.Mvc;
using FlashaApiDemo;
namespace MyApi.controller
{
    [Route("api/[Controller]")]
        [ApiController]
    public class CourseController : ControllerBase
    {
        List<Course>courses=new List<Course>()
        {
            new Course
            {
                Coursename="C++",
                DurationHours=60,
                Id=5,
            },
            new Course
            {
                Coursename="Java",
                DurationHours=90,
                Id=20,
            },
            new Course
            {
                Coursename="C#",
                DurationHours=120,
                Id=12,
            } 
        };
        [HttpGet]
        public List<Course> GetAll()
        {
            return courses;
        }
        [HttpGet("GETCOURSE")]
        public Course? GetCourse(int id)
        {
            Course? course = courses.FirstOrDefault(c => c.Id == id);
            
            return course;
            
        }
        [HttpPost]
        public IActionResult AddCourse([FromBody]Course course)
        {
            courses.Add(course);
            return StatusCode(201,course);
        }

    }
}