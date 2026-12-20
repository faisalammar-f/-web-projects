
namespace FlashaMvc_Demo{
public class Courses
{
    public string ?Coursename{get;set;}
    public int Durationhours{get;set;}
    public string ?Instructor{get;set;}
    public Courses(string cname,int duration, string instructor)
    {
        this.Coursename=cname;
        this.Durationhours=duration;
        this.Instructor=instructor;
    }
}
}