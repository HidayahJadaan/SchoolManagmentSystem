using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagmentSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        [ForeignKey("StudentId")]
        public Students? Students { get; set; } = null!;
        [ForeignKey("CourseId")]
        public Course? Courses { get; set; } = null!;

        public DateTime EnrolledDate { get; set; } = DateTime.Now;


    }
}
