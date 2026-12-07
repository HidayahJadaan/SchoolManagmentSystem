using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Departments
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";
        public List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public List<Course> Courses { get; set; } = new List<Course>();


    }
}
