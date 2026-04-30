using Microsoft.EntityFrameworkCore;
using My_project.Models;

namespace My_project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }

        public DbSet<StudentLocation> studentLocations { get; set; }
    }
}
