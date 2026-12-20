using FlashaApiDemo;
using CourseInterface;
namespace Courseservice
{
  public  class CourseService : ICourseService
    {
      private readonly  List<Course>courses=new List<Course>()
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
        public List<Course> GetAll()
        {
          return courses;  
        }
        public Course? GetCourse(int id)
        {
        
         Course? course=courses.FirstOrDefault(c=>c.Id==id);
         return course;
        }
        public void AddCourse(Course course)
        {
            courses.Add(course);
        }
    }
}