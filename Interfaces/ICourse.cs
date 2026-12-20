using FlashaApiDemo;
namespace CourseInterface
{
  public  interface ICourseService
    {
        List<Course> GetAll();
        Course? GetCourse(int id);
        void AddCourse(Course course);
    }
}