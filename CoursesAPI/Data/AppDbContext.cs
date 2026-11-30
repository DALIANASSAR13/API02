using CoursesAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoursesAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}