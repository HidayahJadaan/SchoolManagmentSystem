using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";
        [Required]
        public string Email { get; set; } = "";
        public int DepartmentId { get; set; }
        public Departments? Department { get; set; }


    }
}
