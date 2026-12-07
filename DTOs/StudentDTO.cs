using System.ComponentModel.DataAnnotations;

namespace SchoolManagmentSystem.DTOs
{
    public class StudentDTO
    {
        public int Id { get; set; }
        public string? StudentName { get; set; }
        public string? Class { get; set; }
        public string? City { get; set; }
        public string? Age { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }

        public DateTime? DOB { get; set; }


    }
}
