using Microsoft.EntityFrameworkCore;

namespace SchoolManagmentSystem.Models
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Students> Students { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<StudentProfile> StudentProfiles { get; set; }

        public DbSet<Classroom> Clsrooms { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DbSet<Assignment> Assignments { get; set; }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<Attendence> attendences { get; set; }
        public DbSet<Exam> Exams { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Students>()
                .HasOne(s => s.Profile)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentProfile>(p => p.StudentId);

            modelBuilder.Entity<Course>()
             .HasOne(c => c.Teacher)
             .WithMany()
             .HasForeignKey(c => c.TeacherId)
             .OnDelete(DeleteBehavior.Restrict);


        }








    }
}
