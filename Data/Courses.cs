using System;
using System.ComponentModel.DataAnnotations;
namespace FlashaApiDemo.Data
{
    public class Courses
    {
        [Key]    
        public int CourseId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Coursename { get; set; }
        public int DurationHours { get; set; }
    }
}
