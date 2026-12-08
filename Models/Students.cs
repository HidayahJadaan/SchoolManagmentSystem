using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.Models
{
    public class Students
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? StudentName { get; set; }
        public string? Class { get; set; }
        public string? City { get; set; }
        public string? Age { get; set; }
        [Required]
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }

        public DateTime? DOB { get; set; }

        public StudentProfile? Profile { get; set; }

        //==============Add
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();



    }
}
