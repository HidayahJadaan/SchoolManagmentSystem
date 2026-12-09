using Microsoft.EntityFrameworkCore;

namespace SchoolManagmentSystem.Models
{
    public class ApplicationDbContext : DbContext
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

        //======================================== Seeding Data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships
            modelBuilder.Entity<Students>()
                .HasOne(s => s.Profile)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentProfile>(p => p.StudentId);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany()
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Assignment)
                .WithMany()
                .HasForeignKey(g => g.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Data: Departments
            Departments dept1 = new Departments { Id = 1, Name = "Computer Engineering" };
            Departments dept2 = new Departments { Id = 2, Name = "Computer Science" };
            modelBuilder.Entity<Departments>().HasData(dept1, dept2);

            // Seed Data: Classrooms
            Classroom room1 = new Classroom { Id = 1, RoomNumber = "Room-101", Capacity = 25 };
            Classroom room2 = new Classroom { Id = 2, RoomNumber = "Room-202", Capacity = 35 };
            modelBuilder.Entity<Classroom>().HasData(room1, room2);

            // Seed Data: Teachers
            Teacher teacher1 = new Teacher { Id = 1, Name = "Oday Fararjeh", Email = "oday@school.com", DepartmentId = 1 };
            Teacher teacher2 = new Teacher { Id = 2, Name = "Emad Atieh", Email = "emad@school.com", DepartmentId = 2 };
            modelBuilder.Entity<Teacher>().HasData(teacher1, teacher2);

            // Seed Data: Students
            Students student1 = new Students
            {
                Id = 1,
                StudentName = "Hedaia Khalil",
                Class = "Full Stack Web Development",
                City = "Amman",
                Age = "26",
                Email = "hedaia@school.com",
                Phone = "0797677693",
                FatherName = "Khalil",
                MotherName = "Jameela",
                DOB = new DateTime(2000,09, 04)
            };

            Students student2 = new Students
            {
                Id = 2,
                StudentName = "Omar Zaid",
                Class = "10th Grade",
                City = "Irbid",
                Age = "16",
                Email = "omar@school.com",
                Phone = "0792222222",
                FatherName = "Zaid Mahmoud",
                MotherName = "Noor Sami",
                DOB = new DateTime(2010, 8, 20)
            };
            modelBuilder.Entity<Students>().HasData(student1, student2);

            // Seed Data: StudentProfiles
            StudentProfile profile1 = new StudentProfile { Id = 1, Address = "Amman - Khalda",  StudentId = 1 };
            StudentProfile profile2 = new StudentProfile { Id = 2, Address = "Irbid - University St", StudentId = 2 };
            modelBuilder.Entity<StudentProfile>().HasData(profile1, profile2);

            // Seed Data: Courses
            Course course1 = new Course { Id = 1, Title = ".NET 10 Web API",  DepartmentId = 1, TeacherId = 1, ClassroomId = 1 };
            Course course2 = new Course { Id = 2, Title = "Calculus I",  DepartmentId = 2, TeacherId = 2, ClassroomId = 2 };
            modelBuilder.Entity<Course>().HasData(course1, course2);

            // Seed Data: Enrollments
            Enrollment enroll1 = new Enrollment { Id = 1, StudentId = 1, CourseId = 1, EnrolledDate = new DateTime(2026, 6, 1) };
            Enrollment enroll2 = new Enrollment { Id = 2, StudentId = 1, CourseId = 2, EnrolledDate = new DateTime(2026, 8, 1) };
            Enrollment enroll3 = new Enrollment { Id = 3, StudentId = 2, CourseId = 1, EnrolledDate = new DateTime(2026, 9, 2) };
            modelBuilder.Entity<Enrollment>().HasData(enroll1, enroll2, enroll3);

            // Seed Data: Attendances
            Attendence att1 = new Attendence { Id = 1, StudentId = 1, CourseId = 1, Date = new DateTime(2026, 12, 1), IsPresent = true };
            Attendence att2 = new Attendence { Id = 2, StudentId = 2, CourseId = 1, Date = new DateTime(2026, 12, 11), IsPresent = false };
            modelBuilder.Entity<Attendence>().HasData(att1, att2);

            // Seed Data: Assignments
            Assignment assign1 = new Assignment { Id = 1, Title = "Build School Web API", DueDate = new DateTime(2026, 12, 15), CourseId = 1 };
            Assignment assign2 = new Assignment { Id = 2, Title = "Sheet 1", DueDate = new DateTime(2026, 12, 18), CourseId = 2 };
            modelBuilder.Entity<Assignment>().HasData(assign1, assign2);

            // Seed Data: Grades
            Grade grade1 = new Grade { Id = 1, StudentId = 1, AssignmentId = 1, Score = 98.5m };
            Grade grade2 = new Grade { Id = 2, StudentId = 2, AssignmentId = 1, Score = 89.0m };
            modelBuilder.Entity<Grade>().HasData(grade1, grade2);

            // Seed Data: Exams
            Exam exam1 = new Exam { Id = 1, Title = "First Months Exam - Web API", ExamDate = new DateTime(2026, 12, 20), TotalMarks = 50, CourseId = 1 };
            Exam exam2 = new Exam { Id = 2, Title = "Final Exam - Calculus", ExamDate = new DateTime(2027, 1, 10), TotalMarks = 100, CourseId = 2 };
            modelBuilder.Entity<Exam>().HasData(exam1, exam2);
        }
    }
}