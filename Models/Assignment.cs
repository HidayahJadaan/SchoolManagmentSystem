using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = "";
        public DateTime DueDate { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }


    }
}
