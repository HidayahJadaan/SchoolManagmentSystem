using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = "";
        public int DepartmentId { get; set; }
        public Departments? Department { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public int ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();




    }
}
