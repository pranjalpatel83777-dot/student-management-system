using Microsoft.EntityFrameworkCore;
using STUDENT_MANAGEMENT_SYSTEM.Models;

namespace STUDENT_MANAGEMENT_SYSTEM.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}