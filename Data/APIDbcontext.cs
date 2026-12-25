

using Microsoft.EntityFrameworkCore;

namespace FlashaApiDemo.Data
{
    public class APIDbcontext : DbContext
    {
        public APIDbcontext(DbContextOptions<APIDbcontext>options):base(options) { }
        public DbSet<Courses> Courses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Courses>().HasData(
                new Courses
                {
                    CourseId = 1,
                    Coursename = "C#",
                    DurationHours = 30
                },
                new Courses
                {
                    CourseId = 2,
                    Coursename = "ASP.NET Core",
                    DurationHours = 40
                },
                new Courses
                {
                    CourseId = 3,
                    Coursename = "SQL Server",
                    DurationHours = 25
                }
            );
        }


    }
}
