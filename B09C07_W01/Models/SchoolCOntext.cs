using Microsoft.EntityFrameworkCore;

namespace B09C07_W01.Models
{
    public class SchoolCOntext:DbContext
    {

        public SchoolCOntext(DbContextOptions<SchoolCOntext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
    }
}
