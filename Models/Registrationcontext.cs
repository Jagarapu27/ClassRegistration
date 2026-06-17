using Microsoft.EntityFrameworkCore;

namespace ClassRegistration.Models
{
    public class RegistrationContext : DbContext
    {
        public RegistrationContext(DbContextOptions<RegistrationContext> options)
            : base(options)
        {
        }

        public DbSet<GSUClass> GSUClasses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GSUClass>().HasData(
                new GSUClass { CourseId = 1, Name = "Internet Programming", Number = "CPSC-8720-02", Department = "Computer Science", Credit = 3, Capacity = 20 },
                new GSUClass { CourseId = 2, Name = "Healthcare Informatics", Number = "HLAD-7109-01", Department = "Health Informatica", Credit = 3, Capacity = 25 },
                new GSUClass { CourseId = 3, Name = "General Chemistry", Number = "CHEM-1000-01", Department = "Chemistry", Credit = 4, Capacity = 30 }
            );
        }
    }
}