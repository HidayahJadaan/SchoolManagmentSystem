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



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Students>()
                .HasOne(s => s.Profile)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentProfile>(p => p.StudentId);

        }








    }
}
