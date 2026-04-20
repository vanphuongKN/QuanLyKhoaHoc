using Microsoft.EntityFrameworkCore;
using Quanlykhoahoc.Models; 

public class SchoolContext : DbContext
{
    public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
}
namespace Quanlykhoahoc.Data
{
    public class SchoolContext
    {
    }
}
