using Microsoft.EntityFrameworkCore;
using System;
namespace FlashaApiDemo.Data
{
	public class AcademyDbContext : DbContext
	{
        public DbSet<Courses> Courses { get; set; }

        public DbSet<Trainee> Trainees { get; set; }
    }
}