using Microsoft.AspNetCore.Mvc;
using FlashaMvc_Demo;

public class CourseController : Controller
{
    public IActionResult Index()
    {
         List<Courses>courses=new List<Courses>()
         {
           new ("C++", 60,"Faisal Ammar"),
           new("C#",75,"ENG.EMAD"),
           new("VB",55,"ali salem"),
         };
         return View(courses);
    }
}