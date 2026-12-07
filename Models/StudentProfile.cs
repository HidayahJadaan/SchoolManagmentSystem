namespace SchoolManagmentSystem.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }
        public string Address { get; set; } = "";
        public int StudentId { get; set; }
        public Students? Student { get; set; }

    }
}
